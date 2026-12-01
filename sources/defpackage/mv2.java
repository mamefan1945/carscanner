package defpackage;

import android.content.Context;
import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.measurement.api.AppMeasurementSdk;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class mv2 implements Runnable {
    public final /* synthetic */ Context zza;
    public final /* synthetic */ String zzb;

    public /* synthetic */ mv2(Context context, String str) {
        this.zza = context;
        this.zzb = str;
    }

    @Override // java.lang.Runnable
    public final void run() {
        Context context = this.zza;
        ns2.a(context);
        js2 js2Var = ns2.zzaG;
        rs2 rs2Var = rs2.d;
        ls2 ls2Var = rs2Var.c;
        ls2 ls2Var2 = rs2Var.c;
        if (((Boolean) ls2Var.a(js2Var)).booleanValue()) {
            return;
        }
        Bundle bundle = new Bundle();
        bundle.putBoolean("measurementEnabled", ((Boolean) ls2Var2.a(ns2.zzav)).booleanValue());
        if (((Boolean) ls2Var2.a(ns2.zzaC)).booleanValue()) {
            bundle.putString("ad_storage", "denied");
            bundle.putString("analytics_storage", "denied");
        }
        AppMeasurementSdk appMeasurementSdk = AppMeasurementSdk.getInstance(context, "FA-Ads", "am", this.zzb, bundle);
        try {
            v03 v03Var = (v03) ia3.k(context, "com.google.android.gms.ads.measurement.DynamiteMeasurementManager", new rc((byte) 27));
            try {
                m81 m81Var = new m81(context);
                tr2 tr2Var = new tr2(appMeasurementSdk);
                t03 t03Var = (t03) v03Var;
                Parcel parcelI1 = t03Var.i1();
                sq2.e(parcelI1, m81Var);
                sq2.e(parcelI1, tr2Var);
                t03Var.n1(parcelI1, 2);
            } catch (RemoteException e) {
                e = e;
                li3.g("#007 Could not call remote method.", e);
            } catch (NullPointerException e2) {
                e = e2;
                li3.g("#007 Could not call remote method.", e);
            }
        } catch (RemoteException | bk3 | NullPointerException e3) {
            e = e3;
        }
    }
}
