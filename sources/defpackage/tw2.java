package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.ads.formats.AdManagerAdViewOptions;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tw2 extends bj2 implements ux2 {
    public tw2(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.client.IAdLoaderBuilder", (byte) 5);
    }

    @Override // defpackage.ux2
    public final void O0(tr2 tr2Var, hk3 hk3Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, tr2Var);
        sq2.c(parcelI1, hk3Var);
        n1(parcelI1, 8);
    }

    @Override // defpackage.ux2
    public final void P(String str, eu2 eu2Var, eu2 eu2Var2) {
        Parcel parcelI1 = i1();
        parcelI1.writeString(str);
        sq2.e(parcelI1, eu2Var);
        sq2.e(parcelI1, eu2Var2);
        n1(parcelI1, 5);
    }

    @Override // defpackage.ux2
    public final jw2 a() {
        jw2 ov2Var;
        Parcel parcelM1 = m1(i1(), 1);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            ov2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdLoader");
            ov2Var = iInterfaceQueryLocalInterface instanceof jw2 ? (jw2) iInterfaceQueryLocalInterface : new ov2(strongBinder, "com.google.android.gms.ads.internal.client.IAdLoader", (byte) 5);
        }
        parcelM1.recycle();
        return ov2Var;
    }

    @Override // defpackage.ux2
    public final void a1(AdManagerAdViewOptions adManagerAdViewOptions) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, adManagerAdViewOptions);
        n1(parcelI1, 15);
    }

    @Override // defpackage.ux2
    public final void g0(ac3 ac3Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, ac3Var);
        n1(parcelI1, 2);
    }

    @Override // defpackage.ux2
    public final void n(au2 au2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, au2Var);
        n1(parcelI1, 10);
    }

    @Override // defpackage.ux2
    public final void u0(ht2 ht2Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, ht2Var);
        n1(parcelI1, 6);
    }
}
