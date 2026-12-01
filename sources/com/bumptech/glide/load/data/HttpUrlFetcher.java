package com.bumptech.glide.load.data;

import android.text.TextUtils;
import android.util.Log;
import com.bumptech.glide.Priority;
import com.bumptech.glide.load.DataSource;
import com.bumptech.glide.load.HttpException;
import com.bumptech.glide.load.model.GlideUrl;
import com.bumptech.glide.util.ContentLengthInputStream;
import com.bumptech.glide.util.LogTime;
import defpackage.b2;
import defpackage.ej0;
import defpackage.qc;
import java.io.IOException;
import java.io.InputStream;
import java.net.HttpURLConnection;
import java.net.MalformedURLException;
import java.net.URISyntaxException;
import java.net.URL;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class HttpUrlFetcher implements DataFetcher<InputStream> {
    public static final qc g = new qc((byte) 10);
    public final GlideUrl a;
    public final int b;
    public final ej0 c;
    public HttpURLConnection d;
    public InputStream e;
    public volatile boolean f;

    public HttpUrlFetcher(GlideUrl glideUrl, int i, ej0 ej0Var) {
        this.a = glideUrl;
        this.b = i;
        this.c = ej0Var;
    }

    public static int a(HttpURLConnection httpURLConnection) {
        try {
            return httpURLConnection.getResponseCode();
        } catch (IOException e) {
            if (!Log.isLoggable("HttpUrlFetcher", 3)) {
                return -1;
            }
            Log.d("HttpUrlFetcher", "Failed to get a response code", e);
            return -1;
        }
    }

    public final InputStream b(URL url, int i, URL url2, Map map) throws HttpException {
        if (i >= 5) {
            throw new HttpException("Too many (> 5) redirects!", -1);
        }
        if (url2 != null) {
            try {
                if (url.toURI().equals(url2.toURI())) {
                    throw new HttpException("In re-direct loop", -1);
                }
            } catch (URISyntaxException unused) {
            }
        }
        int i2 = this.b;
        try {
            ((qc) this.c).getClass();
            HttpURLConnection httpURLConnection = (HttpURLConnection) url.openConnection();
            for (Map.Entry entry : map.entrySet()) {
                httpURLConnection.addRequestProperty((String) entry.getKey(), (String) entry.getValue());
            }
            httpURLConnection.setConnectTimeout(i2);
            httpURLConnection.setReadTimeout(i2);
            httpURLConnection.setUseCaches(false);
            httpURLConnection.setDoInput(true);
            httpURLConnection.setInstanceFollowRedirects(false);
            this.d = httpURLConnection;
            try {
                httpURLConnection.connect();
                this.e = this.d.getInputStream();
                if (this.f) {
                    return null;
                }
                int iA = a(this.d);
                int i3 = iA / 100;
                if (i3 != 2) {
                    if (i3 != 3) {
                        if (iA == -1) {
                            throw new HttpException(iA);
                        }
                        try {
                            throw new HttpException(this.d.getResponseMessage(), iA);
                        } catch (IOException e) {
                            throw new HttpException("Failed to get a response message", iA, e);
                        }
                    }
                    String headerField = this.d.getHeaderField("Location");
                    if (TextUtils.isEmpty(headerField)) {
                        throw new HttpException("Received empty or null redirect url", iA);
                    }
                    try {
                        URL url3 = new URL(url, headerField);
                        cleanup();
                        return b(url3, i + 1, url, map);
                    } catch (MalformedURLException e2) {
                        throw new HttpException(b2.p("Bad redirect url: ", headerField), iA, e2);
                    }
                }
                HttpURLConnection httpURLConnection2 = this.d;
                try {
                    if (TextUtils.isEmpty(httpURLConnection2.getContentEncoding())) {
                        InputStream inputStreamObtain = ContentLengthInputStream.obtain(httpURLConnection2.getInputStream(), httpURLConnection2.getContentLength());
                        this.e = inputStreamObtain;
                        return inputStreamObtain;
                    }
                    if (Log.isLoggable("HttpUrlFetcher", 3)) {
                        Log.d("HttpUrlFetcher", "Got non empty content encoding: " + httpURLConnection2.getContentEncoding());
                    }
                    InputStream inputStream = httpURLConnection2.getInputStream();
                    this.e = inputStream;
                    return inputStream;
                } catch (IOException e3) {
                    throw new HttpException("Failed to obtain InputStream", a(httpURLConnection2), e3);
                }
            } catch (IOException e4) {
                throw new HttpException("Failed to connect or obtain data", a(this.d), e4);
            }
        } catch (IOException e5) {
            throw new HttpException("URL.openConnection threw", 0, e5);
        }
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public void cancel() {
        this.f = true;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public void cleanup() {
        InputStream inputStream = this.e;
        if (inputStream != null) {
            try {
                inputStream.close();
            } catch (IOException unused) {
            }
        }
        HttpURLConnection httpURLConnection = this.d;
        if (httpURLConnection != null) {
            httpURLConnection.disconnect();
        }
        this.d = null;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public Class<InputStream> getDataClass() {
        return InputStream.class;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public DataSource getDataSource() {
        return DataSource.REMOTE;
    }

    @Override // com.bumptech.glide.load.data.DataFetcher
    public void loadData(Priority priority, DataFetcher.DataCallback<? super InputStream> dataCallback) {
        GlideUrl glideUrl = this.a;
        long logTime = LogTime.getLogTime();
        try {
            dataCallback.b(b(glideUrl.toURL(), 0, null, glideUrl.getHeaders()));
        } catch (IOException e) {
            if (Log.isLoggable("HttpUrlFetcher", 3)) {
                Log.d("HttpUrlFetcher", "Failed to load data for url", e);
            }
            dataCallback.a(e);
        } finally {
            if (Log.isLoggable("HttpUrlFetcher", 2)) {
                Log.v("HttpUrlFetcher", "Finished http url fetcher fetch in " + LogTime.getElapsedMillis(logTime));
            }
        }
    }

    public HttpUrlFetcher(GlideUrl glideUrl, int i) {
        this(glideUrl, i, g);
    }
}
