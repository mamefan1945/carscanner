package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xa3 extends rq2 implements q33 {
    public zu2 a;

    @Override // defpackage.q33
    public final void T0(o93 o93Var) {
        this.a = o93Var;
    }

    @Override // defpackage.q33
    public final List e() {
        return Collections.EMPTY_LIST;
    }

    @Override // defpackage.q33
    public final void f() {
        li3.c("The initialization is not processed because MobileAdsSettingsManager is not created successfully.");
        ea3.zza.post(new Runnable() { // from class: wa3
            @Override // java.lang.Runnable
            public final void run() {
                zu2 zu2Var = this.zza.a;
                if (zu2Var != null) {
                    try {
                        zu2Var.B0(Collections.EMPTY_LIST);
                    } catch (RemoteException e) {
                        li3.f("Could not notify onComplete event.", e);
                    }
                }
            }
        });
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        zu2 yu2Var;
        switch (i) {
            case 1:
                f();
                parcel2.writeNoException();
                return true;
            case 2:
                parcel.readFloat();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 3:
                parcel.readString();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 4:
                sq2.f(parcel);
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 5:
                m81.k1(parcel.readStrongBinder());
                parcel.readString();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 6:
                parcel.readString();
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 7:
                parcel2.writeNoException();
                parcel2.writeFloat(1.0f);
                return true;
            case 8:
                parcel2.writeNoException();
                ClassLoader classLoader = sq2.a;
                parcel2.writeInt(0);
                return true;
            case 9:
                parcel2.writeNoException();
                parcel2.writeString("");
                return true;
            case 10:
                parcel.readString();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 11:
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder != null) {
                    strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IAdapterCreator");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 12:
                IBinder strongBinder2 = parcel.readStrongBinder();
                if (strongBinder2 == null) {
                    yu2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.initialization.IInitializationCallback");
                    yu2Var = iInterfaceQueryLocalInterface instanceof zu2 ? (zu2) iInterfaceQueryLocalInterface : new yu2(strongBinder2, "com.google.android.gms.ads.internal.initialization.IInitializationCallback", (byte) 5);
                }
                sq2.b(parcel);
                this.a = yu2Var;
                parcel2.writeNoException();
                return true;
            case 13:
                List list = Collections.EMPTY_LIST;
                parcel2.writeNoException();
                parcel2.writeTypedList(list);
                return true;
            case 14:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 15:
                parcel2.writeNoException();
                return true;
            case 16:
                IBinder strongBinder3 = parcel.readStrongBinder();
                if (strongBinder3 != null) {
                    strongBinder3.queryLocalInterface("com.google.android.gms.ads.internal.client.IOnAdInspectorClosedListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 17:
                sq2.f(parcel);
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 18:
                parcel.readString();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            default:
                return false;
        }
    }

    @Override // defpackage.q33
    public final void c() {
    }

    @Override // defpackage.q33
    public final void A0(m93 m93Var) {
    }

    @Override // defpackage.q33
    public final void F0(nb3 nb3Var) {
    }

    @Override // defpackage.q33
    public final void Z0(m81 m81Var) {
    }

    @Override // defpackage.q33
    public final void c0(nv2 nv2Var) {
    }

    @Override // defpackage.q33
    public final void d1(boolean z) {
    }

    @Override // defpackage.q33
    public final void g(boolean z) {
    }

    @Override // defpackage.q33
    public final void h0(float f) {
    }

    @Override // defpackage.q33
    public final void m(String str) {
    }

    @Override // defpackage.q33
    public final void n0(String str) {
    }

    @Override // defpackage.q33
    public final void w0(m81 m81Var, String str) {
    }
}
