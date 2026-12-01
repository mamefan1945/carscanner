package com.google.android.gms.ads.internal.client;

import android.content.Context;
import defpackage.da3;
import defpackage.e33;
import defpackage.nv2;
import defpackage.rv2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class LiteSdkInfo extends e33 {
    public LiteSdkInfo(Context context) {
        super("com.google.android.gms.ads.internal.client.ILiteSdkInfo");
    }

    @Override // defpackage.h33
    public rv2 getAdapterCreator() {
        return new nv2();
    }

    @Override // defpackage.h33
    public da3 getLiteSdkVersion() {
        return new da3(250505301, 250505300, "24.0.0");
    }
}
