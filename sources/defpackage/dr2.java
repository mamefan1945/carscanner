package defpackage;

import android.app.Activity;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.ResponseInfo;
import com.google.android.gms.ads.appopen.AppOpenAd;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dr2 extends AppOpenAd {
    public final hr2 a;
    public final String b;
    public final er2 c = new er2("com.google.android.gms.ads.internal.appopen.client.IAppOpenFullScreenContentCallback");
    public FullScreenContentCallback d;
    public OnPaidEventListener e;

    public dr2(hr2 hr2Var, String str) {
        this.a = hr2Var;
        this.b = str;
    }

    @Override // com.google.android.gms.ads.appopen.AppOpenAd
    public final String getAdUnitId() {
        return this.b;
    }

    @Override // com.google.android.gms.ads.appopen.AppOpenAd
    public final FullScreenContentCallback getFullScreenContentCallback() {
        return this.d;
    }

    @Override // com.google.android.gms.ads.appopen.AppOpenAd
    public final OnPaidEventListener getOnPaidEventListener() {
        return this.e;
    }

    @Override // com.google.android.gms.ads.appopen.AppOpenAd
    public final ResponseInfo getResponseInfo() {
        y63 y63VarH1;
        try {
            fr2 fr2Var = (fr2) this.a;
            Parcel parcelM1 = fr2Var.m1(fr2Var.i1(), 5);
            y63VarH1 = u63.h1(parcelM1.readStrongBinder());
            parcelM1.recycle();
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            y63VarH1 = null;
        }
        return new ResponseInfo(y63VarH1);
    }

    @Override // com.google.android.gms.ads.appopen.AppOpenAd
    public final void setFullScreenContentCallback(FullScreenContentCallback fullScreenContentCallback) {
        this.d = fullScreenContentCallback;
        this.c.b = fullScreenContentCallback;
    }

    @Override // com.google.android.gms.ads.appopen.AppOpenAd
    public final void setImmersiveMode(boolean z) {
        try {
            fr2 fr2Var = (fr2) this.a;
            Parcel parcelI1 = fr2Var.i1();
            ClassLoader classLoader = sq2.a;
            parcelI1.writeInt(z ? 1 : 0);
            fr2Var.n1(parcelI1, 6);
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.appopen.AppOpenAd
    public final void setOnPaidEventListener(OnPaidEventListener onPaidEventListener) {
        this.e = onPaidEventListener;
        try {
            hr2 hr2Var = this.a;
            tr2 tr2Var = new tr2(onPaidEventListener);
            fr2 fr2Var = (fr2) hr2Var;
            Parcel parcelI1 = fr2Var.i1();
            sq2.e(parcelI1, tr2Var);
            fr2Var.n1(parcelI1, 7);
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.appopen.AppOpenAd
    public final void show(Activity activity) {
        try {
            hr2 hr2Var = this.a;
            m81 m81Var = new m81(activity);
            er2 er2Var = this.c;
            fr2 fr2Var = (fr2) hr2Var;
            Parcel parcelI1 = fr2Var.i1();
            sq2.e(parcelI1, m81Var);
            sq2.e(parcelI1, er2Var);
            fr2Var.n1(parcelI1, 4);
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }
}
