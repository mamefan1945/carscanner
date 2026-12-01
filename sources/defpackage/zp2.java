package defpackage;

import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zp2 extends zr2 {
    public final /* synthetic */ Context b;
    public final /* synthetic */ xq2 c;

    public zp2(xq2 xq2Var, Context context) {
        this.b = context;
        this.c = xq2Var;
    }

    @Override // defpackage.zr2
    public final Object a() {
        xq2.g(this.b, "mobile_ads_settings");
        return new xa3("com.google.android.gms.ads.internal.client.IMobileAdsSettingManager");
    }

    @Override // defpackage.zr2
    public final Object b(a23 a23Var) {
        q33 i33Var;
        m81 m81Var = new m81(this.b);
        Parcel parcelI1 = a23Var.i1();
        sq2.e(parcelI1, m81Var);
        parcelI1.writeInt(250505300);
        Parcel parcelM1 = a23Var.m1(parcelI1, 9);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            i33Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IMobileAdsSettingManager");
            i33Var = iInterfaceQueryLocalInterface instanceof q33 ? (q33) iInterfaceQueryLocalInterface : new i33(strongBinder);
        }
        parcelM1.recycle();
        return i33Var;
    }

    @Override // defpackage.zr2
    public final Object c() {
        Context context = this.b;
        ns2.a(context);
        boolean zBooleanValue = ((Boolean) rs2.d.c.a(ns2.zzkD)).booleanValue();
        xq2 xq2Var = this.c;
        if (!zBooleanValue) {
            du2 du2Var = (du2) xq2Var.c;
            try {
                m81 m81Var = new m81(context);
                v33 v33Var = (v33) du2Var.c(context);
                Parcel parcelI1 = v33Var.i1();
                sq2.e(parcelI1, m81Var);
                parcelI1.writeInt(250505300);
                Parcel parcelM1 = v33Var.m1(parcelI1, 1);
                IBinder strongBinder = parcelM1.readStrongBinder();
                parcelM1.recycle();
                if (strongBinder == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IMobileAdsSettingManager");
                return iInterfaceQueryLocalInterface instanceof q33 ? (q33) iInterfaceQueryLocalInterface : new i33(strongBinder);
            } catch (RemoteException e) {
                e = e;
                li3.f("Could not get remote MobileAdsSettingManager.", e);
                return null;
            } catch (qk1 e2) {
                e = e2;
                li3.f("Could not get remote MobileAdsSettingManager.", e);
                return null;
            }
        }
        try {
            m81 m81Var2 = new m81(context);
            v33 v33Var2 = (v33) ia3.k(context, "com.google.android.gms.ads.ChimeraMobileAdsSettingManagerCreatorImpl", new rc((byte) 24));
            Parcel parcelI2 = v33Var2.i1();
            sq2.e(parcelI2, m81Var2);
            parcelI2.writeInt(250505300);
            Parcel parcelM2 = v33Var2.m1(parcelI2, 1);
            IBinder strongBinder2 = parcelM2.readStrongBinder();
            parcelM2.recycle();
            if (strongBinder2 == null) {
                return null;
            }
            IInterface iInterfaceQueryLocalInterface2 = strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IMobileAdsSettingManager");
            return iInterfaceQueryLocalInterface2 instanceof q33 ? (q33) iInterfaceQueryLocalInterface2 : new i33(strongBinder2);
        } catch (RemoteException e3) {
            e = e3;
            xx2 xx2VarA = vx2.a(context);
            xq2Var.getClass();
            xx2VarA.e("ClientApiBroker.getMobileAdsSettingsManager", e);
            return null;
        } catch (bk3 e4) {
            e = e4;
            xx2 xx2VarA2 = vx2.a(context);
            xq2Var.getClass();
            xx2VarA2.e("ClientApiBroker.getMobileAdsSettingsManager", e);
            return null;
        } catch (NullPointerException e5) {
            e = e5;
            xx2 xx2VarA3 = vx2.a(context);
            xq2Var.getClass();
            xx2VarA3.e("ClientApiBroker.getMobileAdsSettingsManager", e);
            return null;
        }
    }
}
