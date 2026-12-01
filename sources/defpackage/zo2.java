package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zo2 extends zr2 {
    public final /* synthetic */ Context b;
    public final /* synthetic */ hk3 c;
    public final /* synthetic */ String d;
    public final /* synthetic */ nv2 e;
    public final /* synthetic */ xq2 f;

    public zo2(xq2 xq2Var, Context context, hk3 hk3Var, String str, nv2 nv2Var) {
        this.b = context;
        this.c = hk3Var;
        this.d = str;
        this.e = nv2Var;
        this.f = xq2Var;
    }

    @Override // defpackage.zr2
    public final Object a() {
        xq2.g(this.b, "interstitial");
        return new ua3();
    }

    @Override // defpackage.zr2
    public final Object b(a23 a23Var) {
        yy2 ey2Var;
        m81 m81Var = new m81(this.b);
        Parcel parcelI1 = a23Var.i1();
        sq2.e(parcelI1, m81Var);
        sq2.c(parcelI1, this.c);
        parcelI1.writeString(this.d);
        sq2.e(parcelI1, this.e);
        parcelI1.writeInt(250505300);
        Parcel parcelM1 = a23Var.m1(parcelI1, 2);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            ey2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdManager");
            ey2Var = iInterfaceQueryLocalInterface instanceof yy2 ? (yy2) iInterfaceQueryLocalInterface : new ey2(strongBinder);
        }
        parcelM1.recycle();
        return ey2Var;
    }

    @Override // defpackage.zr2
    public final /* bridge */ /* synthetic */ Object c() {
        return ((du2) this.f.a).d(this.b, this.c, this.d, this.e, 2);
    }
}
