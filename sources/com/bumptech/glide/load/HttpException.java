package com.bumptech.glide.load;

import java.io.IOException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HttpException extends IOException {
    public static final int UNKNOWN = -1;
    public final int a;

    public HttpException(String str, int i, Throwable th) {
        super(str + ", status code: " + i, th);
        this.a = i;
    }

    public int getStatusCode() {
        return this.a;
    }

    @Deprecated
    public HttpException(String str) {
        this(str, -1);
    }

    public HttpException(String str, int i) {
        this(str, i, null);
    }

    public HttpException(int i) {
        this("Http request failed", i);
    }
}
