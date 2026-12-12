<Query Kind="Program">
  <NuGetReference>SS.PaddleOCR</NuGetReference>
  <NuGetReference>SS.PaddleOCR.Models.ChineseV6Tiny</NuGetReference>
  <NuGetReference>SS.PaddleOCR.Models.KoreanV5</NuGetReference>
  <NuGetReference>SS.PaddleOCR.Models.ArabicV5</NuGetReference>
  <NuGetReference Version="2.1.0">Sdcb.SimdCodecs</NuGetReference>
  <Namespace>Sdcb.SimdCodecs</Namespace>
  <Namespace>Sdcb.SimdCodecs.Abstractions</Namespace>
  <Namespace>SS.PaddleOCR</Namespace>
  <Namespace>SS.PaddleOCR.Models.ChineseV6Tiny</Namespace>
  <Namespace>SS.PaddleOCR.Models.TextLineOrientation</Namespace>
  <Namespace>SS.PaddleOCR.Models.KoreanV5</Namespace>
  <Namespace>SS.PaddleOCR.Models.ArabicV5</Namespace>
  <Namespace>System.Linq</Namespace>
  <Namespace>System.Net.Http</Namespace>
  <Namespace>System.Threading.Tasks</Namespace>
</Query>

async Task Main()
{
	using HttpClient http = new();
	using PixelBuffer koreanLine = ImageCodecs.Decode(await http.GetByteArrayAsync("https://raw.githubusercontent.com/sdcb/SimdPaddleOCR/main/test/assets/v3/rec/korean.png"), PixelFormat.Bgr24);
	using PixelBuffer arabicLine = ImageCodecs.Decode(await http.GetByteArrayAsync("https://raw.githubusercontent.com/sdcb/SimdPaddleOCR/main/test/assets/v3/rec/arabic.png"), PixelFormat.Bgr24);

	// PP-OCRv5 language packages ship the recognition model and its dictionary only.
	using PaddleOcrRecognizer korean = new(KoreanV5Model.OpenRead(), KoreanV5Model.OpenDictionary());
	Console.WriteLine(korean.Recognize(koreanLine.Pixels, koreanLine.Width, koreanLine.Height, koreanLine.Stride).Text);

	// Arabic: the dictionary has right-to-left letters, so the default Bidi = Auto returns logical order (as PaddleX does).
	using PaddleOcrRecognizer arabic = new(ArabicV5Model.OpenRead(), ArabicV5Model.OpenDictionary());
	Console.WriteLine($"{arabic.Recognize(arabicLine.Pixels, arabicLine.Width, arabicLine.Height, arabicLine.Stride).Text} (reordered: {arabic.ReordersRightToLeft})");

	// Whole pages: pair a v5 recognizer with the v6 detector and text-line orientation classifier.
	using PaddleOcrAll koreanPage = PaddleOcrAll.Load(
		ChineseV6TinyModel.Detection.OpenRead(), TextLineOrientationModel.Provider.OpenRead(),
		KoreanV5Model.OpenRead(), KoreanV5Model.OpenDictionary());
	Console.WriteLine(koreanPage.Run(koreanLine.Pixels, koreanLine.Width, koreanLine.Height, koreanLine.Stride).Text);
}
