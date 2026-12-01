package com.google.android.gms.ads;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AdValue {
    public final int a;
    public final String b;
    public final long c;

    public AdValue(int i, String str, long j) {
        this.a = i;
        this.b = str;
        this.c = j;
    }

    public static AdValue zza(int i, String str, long j) {
        return new AdValue(i, str, j);
    }

    public String getCurrencyCode() {
        return this.b;
    }

    public int getPrecisionType() {
        return this.a;
    }

    public long getValueMicros() {
        return this.c;
    }
}
