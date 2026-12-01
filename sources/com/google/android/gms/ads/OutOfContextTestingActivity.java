package com.google.android.gms.ads;

import android.app.Activity;
import android.content.Intent;
import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import android.widget.LinearLayout;
import defpackage.gh1;
import defpackage.is2;
import defpackage.m81;
import defpackage.nv2;
import defpackage.og1;
import defpackage.qm2;
import defpackage.sq2;
import defpackage.xq2;
import defpackage.y53;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class OutOfContextTestingActivity extends Activity {
    public static final String AD_UNIT_KEY = "adUnit";
    public static final String CLASS_NAME = "com.google.android.gms.ads.OutOfContextTestingActivity";

    @Override // android.app.Activity
    public final void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        xq2 xq2Var = is2.e.b;
        nv2 nv2Var = new nv2();
        xq2Var.getClass();
        y53 y53Var = (y53) new qm2(this, nv2Var).d(this, false);
        if (y53Var == null) {
            finish();
            return;
        }
        setContentView(gh1.admob_empty_layout);
        LinearLayout linearLayout = (LinearLayout) findViewById(og1.layout);
        Intent intent = getIntent();
        if (intent == null) {
            finish();
            return;
        }
        String stringExtra = intent.getStringExtra(AD_UNIT_KEY);
        if (stringExtra == null) {
            finish();
            return;
        }
        try {
            m81 m81Var = new m81(this);
            m81 m81Var2 = new m81(linearLayout);
            Parcel parcelI1 = y53Var.i1();
            parcelI1.writeString(stringExtra);
            sq2.e(parcelI1, m81Var);
            sq2.e(parcelI1, m81Var2);
            y53Var.n1(parcelI1, 1);
        } catch (RemoteException unused) {
            finish();
        }
    }
}
