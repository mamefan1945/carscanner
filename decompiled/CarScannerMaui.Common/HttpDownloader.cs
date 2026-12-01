using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace CarScannerMaui.Common;

public class HttpDownloader
{
	public enum Server
	{
		Unknown,
		node2,
		node3,
		node4
	}

	private static HttpClient client;

	private static readonly Lazy<X509Certificate2Collection> customRootCertificates = new Lazy<X509Certificate2Collection>(() => LoadCustomRootCertificates());

	private static readonly Lazy<X509Certificate2Collection> customIntermediateCertificates = new Lazy<X509Certificate2Collection>(() => LoadCustomIntermediateCertificates());

	public static Server BestServer = Server.Unknown;

	public static HttpClient Client
	{
		get
		{
			if (client == null)
			{
				if (OperatingSystem.IsAndroid())
				{
					client = new HttpClient(new SocketsHttpHandler
					{
						AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate),
						SslOptions = new SslClientAuthenticationOptions
						{
							RemoteCertificateValidationCallback = ValidateServerCertificate
						}
					});
				}
				else
				{
					client = new HttpClient();
				}
			}
			return client;
		}
	}

	private static bool ValidateServerCertificate(object sender, X509Certificate? certificate, X509Chain? systemChain, SslPolicyErrors sslPolicyErrors)
	{
		switch (sslPolicyErrors)
		{
		case SslPolicyErrors.None:
			return true;
		default:
			return false;
		case SslPolicyErrors.RemoteCertificateChainErrors:
		{
			if (certificate == null)
			{
				return false;
			}
			X509Certificate2 x509Certificate = null;
			try
			{
				X509Certificate2 x509Certificate2 = certificate as X509Certificate2;
				if (x509Certificate2 == null)
				{
					x509Certificate = X509CertificateLoader.LoadCertificate(certificate.GetRawCertData());
					x509Certificate2 = x509Certificate;
				}
				using X509Chain x509Chain = new X509Chain();
				x509Chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
				x509Chain.ChainPolicy.CustomTrustStore.AddRange(customRootCertificates.Value);
				x509Chain.ChainPolicy.ExtraStore.AddRange(customIntermediateCertificates.Value);
				if (systemChain != null)
				{
					foreach (X509ChainElement chainElement in systemChain.ChainElements)
					{
						X509Certificate2 certificate2 = chainElement.Certificate;
						if (!string.Equals(certificate2.Thumbprint, x509Certificate2.Thumbprint, StringComparison.OrdinalIgnoreCase))
						{
							x509Chain.ChainPolicy.ExtraStore.Add(certificate2);
						}
					}
				}
				x509Chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
				x509Chain.ChainPolicy.VerificationFlags = X509VerificationFlags.NoFlag;
				return x509Chain.Build(x509Certificate2);
			}
			catch (Exception)
			{
				return false;
			}
			finally
			{
				x509Certificate?.Dispose();
			}
		}
		}
	}

	private static X509Certificate2Collection LoadCustomRootCertificates()
	{
		X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
		LoadPemFromPackage(x509Certificate2Collection, "isrg_root_x1.pem");
		LoadPemFromPackage(x509Certificate2Collection, "root-yr.pem");
		LoadPemFromPackage(x509Certificate2Collection, "gtsr4.pem");
		return x509Certificate2Collection;
	}

	private static X509Certificate2Collection LoadCustomIntermediateCertificates()
	{
		X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
		LoadPemFromPackage(x509Certificate2Collection, "int-yr1.pem");
		LoadPemFromPackage(x509Certificate2Collection, "int-yr2.pem");
		LoadPemFromPackage(x509Certificate2Collection, "int-yr3.pem");
		LoadPemFromPackage(x509Certificate2Collection, "we1x.pem");
		LoadPemFromPackage(x509Certificate2Collection, "we2x.pem");
		return x509Certificate2Collection;
	}

	private static void LoadPemFromPackage(X509Certificate2Collection collection, string fileName)
	{
		using Stream stream = FileSystem.OpenAppPackageFileAsync(fileName).GetAwaiter().GetResult();
		using StreamReader streamReader = new StreamReader(stream);
		string text = streamReader.ReadToEnd();
		X509Certificate2Collection x509Certificate2Collection = new X509Certificate2Collection();
		x509Certificate2Collection.ImportFromPem(text);
		if (x509Certificate2Collection.Count == 0)
		{
			throw new InvalidOperationException("No certificates found in '" + fileName + "'.");
		}
		collection.AddRange(x509Certificate2Collection);
	}

	public static async Task<string> Get(string[] uris, int timeOutSeconds = 10, Func<string, string, bool>? verifyData = null, bool useBestServer = true)
	{
		if (useBestServer)
		{
			if (BestServer == Server.Unknown)
			{
				await CheckPing();
			}
			if (BestServer != Server.Unknown)
			{
				string bestServerUri = "https://" + BestServer.ToString() + ".carscanner.info";
				uris = uris.OrderByDescending((string text2) => text2.StartsWith(bestServerUri)).ToArray();
			}
		}
		string[] array = uris;
		foreach (string uri in array)
		{
			string text = await Get(uri, timeOutSeconds);
			if (text != null && (verifyData == null || verifyData(uri, text)))
			{
				return text;
			}
		}
		return null;
	}

	public static async Task DownloadFileAsync(string url, IProgress<double> progress, CancellationToken token, Stream outputStream, int bufferSize = 65536)
	{
		_ = 3;
		try
		{
			using HttpResponseMessage response = await Client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token);
			if (!response.IsSuccessStatusCode)
			{
				throw new Exception($"The request returned with HTTP status code {response.StatusCode}");
			}
			_ = response.Content.Headers?.ContentDisposition?.FileName;
			long totalData = response.Content.Headers.ContentLength ?? (-1);
			bool canSendProgress = totalData != -1 && progress != null;
			using Stream stream = await response.Content.ReadAsStreamAsync();
			long totalRead = 0L;
			byte[] buffer = new byte[bufferSize];
			bool isMoreDataToRead = true;
			do
			{
				token.ThrowIfCancellationRequested();
				int read = await stream.ReadAsync(buffer, 0, buffer.Length, token);
				if (read == 0)
				{
					isMoreDataToRead = false;
					continue;
				}
				await outputStream.WriteAsync(buffer, 0, read);
				totalRead += read;
				if (canSendProgress)
				{
					progress.Report((double)totalRead * 1.0 / ((double)totalData * 1.0) * 100.0);
				}
			}
			while (isMoreDataToRead);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public static async Task<string> Get(string uri, int timeOutSeconds = 10)
	{
		string str_result = null;
		using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeOutSeconds));
		using HttpRequestMessage http_request = new HttpRequestMessage
		{
			RequestUri = new Uri(uri),
			Method = HttpMethod.Get
		};
		_ = 1;
		try
		{
			using HttpResponseMessage response = await Client.SendAsync(http_request, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				str_result = await response.Content.ReadAsStringAsync();
			}
		}
		catch (Exception)
		{
		}
		return str_result;
	}

	public static async Task<string> Post(string[] uris, string data, int timeOutSeconds = 10, Action<HttpContent> contentPostprocessor = null, Action<Exception, string> errorLog = null)
	{
		for (int num = 0; num < uris.Length; num++)
		{
			string text = await Post(uris[num], data, timeOutSeconds, contentPostprocessor, errorLog);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return null;
	}

	public static async Task<string> Post(string uri, string data, int timeOutSeconds = 10, Action<HttpContent> contentPostprocessor = null, Action<Exception, string> errorLog = null)
	{
		string str_result = null;
		HttpContent httpContent = new StringContent(data);
		contentPostprocessor?.Invoke(httpContent);
		using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeOutSeconds));
		using HttpRequestMessage http_request = new HttpRequestMessage
		{
			RequestUri = new Uri(uri),
			Method = HttpMethod.Post,
			Content = httpContent
		};
		_ = 1;
		try
		{
			using HttpResponseMessage response = await Client.SendAsync(http_request, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				str_result = await response.Content.ReadAsStringAsync();
			}
		}
		catch (Exception arg)
		{
			errorLog?.Invoke(arg, uri);
		}
		return str_result;
	}

	public static async Task<Server> CheckPing()
	{
		_ = 2;
		try
		{
			string text = await Get("https://node2.carscanner.info/ping/ping", 4);
			if (text != null && text.Contains("PING!"))
			{
				BestServer = Server.node2;
				return Server.node2;
			}
			string text2 = await Get("https://node4.carscanner.info/ping/ping", 4);
			if (text2 != null && text2.Contains("PING!"))
			{
				BestServer = Server.node4;
				return Server.node4;
			}
			string text3 = await Get("https://node3.carscanner.info/ping/ping", 4);
			if (text3 != null && text3.Contains("PING!"))
			{
				BestServer = Server.node3;
				return Server.node3;
			}
		}
		catch (Exception)
		{
		}
		return Server.Unknown;
	}
}
