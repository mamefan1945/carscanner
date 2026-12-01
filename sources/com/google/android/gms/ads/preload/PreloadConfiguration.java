package com.google.android.gms.ads.preload;

import com.google.android.gms.ads.AdFormat;
import com.google.android.gms.ads.AdRequest;
import defpackage.vc1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PreloadConfiguration {
    public final String a;
    public final AdFormat b;
    public final AdRequest c;
    public final int d;

    public /* synthetic */ PreloadConfiguration(vc1 vc1Var) {
        this.a = vc1Var.a;
        this.b = vc1Var.b;
        this.c = vc1Var.c;
        this.d = vc1Var.d;
    }

    public AdFormat getAdFormat() {
        return this.b;
    }

    public AdRequest getAdRequest() {
        return this.c;
    }

    public String getAdUnitId() {
        return this.a;
    }

    public int getBufferSize() {
        return this.d;
    }
}
