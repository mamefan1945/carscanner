package defpackage;

import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.os.RemoteException;
import com.google.android.gms.ads.nativead.NativeAd;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xw2 extends NativeAd.Image {
    public final kt2 a;
    public final Drawable b;
    public final Uri c;
    public final double d;
    public final int e;
    public final int f;

    public xw2(kt2 kt2Var) {
        Drawable drawable;
        double dZzb;
        int i;
        this.a = kt2Var;
        Uri uriA = null;
        try {
            IObjectWrapper iObjectWrapperD = kt2Var.d();
            drawable = iObjectWrapperD != null ? (Drawable) m81.l1(iObjectWrapperD) : null;
        } catch (RemoteException e) {
            li3.d("", e);
        }
        this.b = drawable;
        try {
            uriA = this.a.a();
        } catch (RemoteException e2) {
            li3.d("", e2);
        }
        this.c = uriA;
        try {
            dZzb = this.a.zzb();
        } catch (RemoteException e3) {
            li3.d("", e3);
            dZzb = 1.0d;
        }
        this.d = dZzb;
        int iB = -1;
        try {
            i = this.a.i();
        } catch (RemoteException e4) {
            li3.d("", e4);
            i = -1;
        }
        this.e = i;
        try {
            iB = this.a.b();
        } catch (RemoteException e5) {
            li3.d("", e5);
        }
        this.f = iB;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd.Image
    public final Drawable getDrawable() {
        return this.b;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd.Image
    public final double getScale() {
        return this.d;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd.Image
    public final Uri getUri() {
        return this.c;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd.Image
    public final int zza() {
        return this.f;
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd.Image
    public final int zzb() {
        return this.e;
    }
}
