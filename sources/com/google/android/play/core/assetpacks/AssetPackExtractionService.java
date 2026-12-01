package com.google.android.play.core.assetpacks;

import android.app.Service;
import android.content.Context;
import android.content.Intent;
import android.os.IBinder;
import defpackage.b43;
import defpackage.l03;
import defpackage.qw2;
import defpackage.rr2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AssetPackExtractionService extends Service {
    public rr2 a;

    @Override // android.app.Service
    public final IBinder onBind(Intent intent) {
        return this.a;
    }

    @Override // android.app.Service
    public final void onCreate() {
        l03 l03Var;
        super.onCreate();
        Context applicationContext = getApplicationContext();
        synchronized (b43.class) {
            l03Var = b43.a;
            if (l03Var == null) {
                Context applicationContext2 = applicationContext.getApplicationContext();
                if (applicationContext2 != null) {
                    applicationContext = applicationContext2;
                }
                l03 l03Var2 = new l03(new qw2(applicationContext, (byte) 12));
                b43.a = l03Var2;
                l03Var = l03Var2;
            }
        }
        this.a = (rr2) l03Var.b.mo70a();
    }
}
