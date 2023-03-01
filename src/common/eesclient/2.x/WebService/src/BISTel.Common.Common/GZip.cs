using System;
using System.IO;
using System.IO.Compression;

namespace BISTel.Common.Common
{
	/// <summary>
	/// Decompress using GZip Algorithm
	/// </summary>
	/// <remarks>
	/// by martin
	/// </remarks>
	public class GZip
	{
		public GZip()
		{
		}

		/// <summary>
		/// get string data after decompress
		/// </summary>
		/// <param name="source"></param>
		/// <returns></returns>
		public string Decompress(object source)
		{
			byte[] buffers;

			try
			{
				buffers = (byte[])source;
			}
			catch (Exception ex)
			{
				throw ex;
			}

			return Decompress(buffers);
		}

		/// <summary>
		/// get string data after decompress
		/// </summary>
		/// <param name="source"></param>
		/// <returns></returns>
		public string Decompress(byte[] source)
		{
			string decomp;

			using (MemoryStream msSource = new MemoryStream(source))
			{
				using (MemoryStream msDestination = new MemoryStream())
				{
					Decompress(msSource, msDestination);

					using (StreamReader sr = new StreamReader(msDestination))
					{
						decomp = sr.ReadToEnd();
					}
				}
			}

			return decomp;
		}

		/// <summary>
		/// get stream data after decompress
		/// </summary>
		/// <param name="source"></param>
		/// <returns></returns>
		public StreamReader DecompressForStream(object source)
		{
			byte[] buffers;

			try
			{
				buffers = (byte[])source;
			}
			catch (Exception ex)
			{
				throw ex;
			}

			return DecompressForStream(buffers);
		}

		/// <summary>
		/// get stream data after decompress
		/// </summary>
		/// <param name="source"></param>
		/// <returns></returns>
		public StreamReader DecompressForStream(byte[] source)
		{
			StreamReader srReturn;

			using (MemoryStream msSource = new MemoryStream(source))
			{
				MemoryStream msDestination = new MemoryStream();

				Decompress(msSource, msDestination);

				srReturn = new StreamReader(msDestination);
			}

			return srReturn;
		}

		/// <summary>
		/// decompress data
		/// </summary>
		/// <param name="source"></param>
		/// <param name="destination"></param>
		private static void Decompress(Stream source, Stream destination)
		{
			using (GZipStream input = new GZipStream(source, CompressionMode.Decompress))
			{
				Pump(input, destination);
			}
		}

		/// <summary>
		/// copy decompressed data
		/// </summary>
		/// <param name="input"></param>
		/// <param name="output"></param>
		private static void Pump(Stream input, Stream output)
		{
			byte[] buffers = new byte[8192];
			int n;

			while ((n = input.Read(buffers, 0, buffers.Length)) != 0)
			{
				output.Write(buffers, 0, n);
			}

			output.Position = 0;
		}
	}
}
