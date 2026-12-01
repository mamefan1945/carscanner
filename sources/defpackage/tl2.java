package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tl2 extends zr2 {
    public final /* synthetic */ Context b;
    public final /* synthetic */ String c;
    public final /* synthetic */ nv2 d;

    public tl2(Context context, String str, nv2 nv2Var) {
        this.b = context;
        this.c = str;
        this.d = nv2Var;
    }

    @Override // defpackage.zr2
    public final Object a() {
        xq2.g(this.b, "rewarded");
        return new hb3("com.google.android.gms.ads.internal.rewarded.client.IRewardedAd");
    }

    @Override // defpackage.zr2
    public final Object b(a23 a23Var) {
        ly2 ky2Var;
        m81 m81Var = new m81(this.b);
        Parcel parcelI1 = a23Var.i1();
        sq2.e(parcelI1, m81Var);
        parcelI1.writeString(this.c);
        sq2.e(parcelI1, this.d);
        parcelI1.writeInt(250505300);
        Parcel parcelM1 = a23Var.m1(parcelI1, 12);
        IBinder strongBinder = parcelM1.readStrongBinder();
        int i = hb3.a;
        if (strongBinder == null) {
            ky2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardedAd");
            ky2Var = iInterfaceQueryLocalInterface instanceof ly2 ? (ly2) iInterfaceQueryLocalInterface : new ky2(strongBinder);
        }
        parcelM1.recycle();
        return ky2Var;
    }

    @Override // defpackage.zr2
    public final Object c() {
        String str = this.c;
        nv2 nv2Var = this.d;
        Context context = this.b;
        try {
            IBinder iBinderS1 = ((my2) ia3.k(context, "com.google.android.gms.ads.rewarded.ChimeraRewardedAdCreatorImpl", new wx2((byte) 1))).s1(new m81(context), str, nv2Var);
            if (iBinderS1 == null) {
                return null;
            }
            IInterface iInterfaceQueryLocalInterface = iBinderS1.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardedAd");
            return iInterfaceQueryLocalInterface instanceof ly2 ? (ly2) iInterfaceQueryLocalInterface : new ky2(iBinderS1);
        } catch (RemoteException e) {
            e = e;
            li3.g("#007 Could not call remote method.", e);
            return null;
        } catch (bk3 e2) {
            e = e2;
            li3.g("#007 Could not call remote method.", e);
            return null;
        }
    }
}
