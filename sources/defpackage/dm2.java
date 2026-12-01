package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.AdActivity;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dm2 extends zr2 {
    public final /* synthetic */ AdActivity b;
    public final /* synthetic */ xq2 c;

    public dm2(xq2 xq2Var, AdActivity adActivity) {
        this.b = adActivity;
        this.c = xq2Var;
    }

    @Override // defpackage.zr2
    public final /* bridge */ /* synthetic */ Object a() {
        xq2.g(this.b, "ad_overlay");
        return null;
    }

    @Override // defpackage.zr2
    public final Object b(a23 a23Var) {
        lx2 jx2Var;
        m81 m81Var = new m81(this.b);
        Parcel parcelI1 = a23Var.i1();
        sq2.e(parcelI1, m81Var);
        Parcel parcelM1 = a23Var.m1(parcelI1, 8);
        IBinder strongBinder = parcelM1.readStrongBinder();
        int i = kx2.a;
        if (strongBinder == null) {
            jx2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.overlay.client.IAdOverlay");
            jx2Var = iInterfaceQueryLocalInterface instanceof lx2 ? (lx2) iInterfaceQueryLocalInterface : new jx2(strongBinder);
        }
        parcelM1.recycle();
        return jx2Var;
    }

    @Override // defpackage.zr2
    public final Object c() {
        AdActivity adActivity = this.b;
        ns2.a(adActivity);
        boolean zBooleanValue = ((Boolean) rs2.d.c.a(ns2.zzkD)).booleanValue();
        xq2 xq2Var = this.c;
        if (zBooleanValue) {
            try {
                m81 m81Var = new m81(adActivity);
                mx2 mx2Var = (mx2) ((ox2) ia3.k(adActivity, "com.google.android.gms.ads.ChimeraAdOverlayCreatorImpl", new qc((byte) 21)));
                Parcel parcelI1 = mx2Var.i1();
                sq2.e(parcelI1, m81Var);
                Parcel parcelM1 = mx2Var.m1(parcelI1, 1);
                IBinder strongBinder = parcelM1.readStrongBinder();
                parcelM1.recycle();
                int i = kx2.a;
                if (strongBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.overlay.client.IAdOverlay");
                return iInterfaceQueryLocalInterface instanceof lx2 ? (lx2) iInterfaceQueryLocalInterface : new jx2(strongBinder);
            } catch (RemoteException | bk3 | NullPointerException e) {
                xx2 xx2VarA = vx2.a(adActivity.getApplicationContext());
                xq2Var.getClass();
                xx2VarA.e("ClientApiBroker.createAdOverlay", e);
                return null;
            }
        }
        du2 du2Var = (du2) xq2Var.e;
        try {
            m81 m81Var2 = new m81(adActivity);
            mx2 mx2Var2 = (mx2) ((ox2) du2Var.c(adActivity));
            Parcel parcelI2 = mx2Var2.i1();
            sq2.e(parcelI2, m81Var2);
            Parcel parcelM2 = mx2Var2.m1(parcelI2, 1);
            IBinder strongBinder2 = parcelM2.readStrongBinder();
            parcelM2.recycle();
            if (strongBinder2 == null) {
                return null;
            }
            IInterface iInterfaceQueryLocalInterface2 = strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.overlay.client.IAdOverlay");
            return iInterfaceQueryLocalInterface2 instanceof lx2 ? (lx2) iInterfaceQueryLocalInterface2 : new jx2(strongBinder2);
        } catch (RemoteException e2) {
            li3.f("Could not create remote AdOverlay.", e2);
            return null;
        } catch (qk1 e3) {
            li3.f("Could not create remote AdOverlay.", e3);
            return null;
        }
    }
}
