package com.google.android.gms.ads;

import android.app.Activity;
import android.content.Intent;
import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import defpackage.bx2;
import defpackage.dx2;
import defpackage.is2;
import defpackage.li3;
import defpackage.nn2;
import defpackage.nv2;
import defpackage.sq2;
import defpackage.xq2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NotificationHandlerActivity extends Activity {
    public static final String CLASS_NAME = "com.google.android.gms.ads.NotificationHandlerActivity";

    @Override // android.app.Activity
    public final void onCreate(Bundle bundle) {
        super.onCreate(bundle);
        try {
            xq2 xq2Var = is2.e.b;
            nv2 nv2Var = new nv2();
            xq2Var.getClass();
            dx2 dx2Var = (dx2) new nn2(this, nv2Var).d(this, false);
            if (dx2Var == null) {
                li3.c("OfflineUtils is null");
                return;
            }
            Intent intent = getIntent();
            bx2 bx2Var = (bx2) dx2Var;
            Parcel parcelI1 = bx2Var.i1();
            sq2.c(parcelI1, intent);
            bx2Var.n1(parcelI1, 1);
        } catch (RemoteException e) {
            li3.c("RemoteException calling handleNotificationIntent: ".concat(e.toString()));
        }
    }

    @Override // android.app.Activity
    public final void onResume() {
        super.onResume();
        finish();
    }
}
