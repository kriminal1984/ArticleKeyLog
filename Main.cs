/*
 *	ArticleKeyLog - Basic Keystroke Mining
 *
 *	Date:	05/12/2005
 *
 *	Author:	Alexander Kent
 *
 *	Description:	Sample Application for the Code Project (www.codeproject.com)
 */

using System;

namespace ArticleKeyLog
{
	/// <summary>
	/// Summary description for MainApp.
	/// </summary>
	class MainApp
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main(string[] args)
		{
			KeyLog_Test.Keylogger kl = new KeyLog_Test.Keylogger();

			kl.Enabled = true; // enable key logging

			kl.FlushInterval = 60000; // set buffer flush interval

			//kl.Flush2File(@"a:\logfile.txt", true); // force buffer flush
			
			Console.ReadLine();

		}
	}
}
