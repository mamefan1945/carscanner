package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cw2 extends rq2 implements tv2 {
    public final v3 a;
    public final dy2 b;

    public cw2(v3 v3Var, dy2 dy2Var) {
        super("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
        this.a = v3Var;
        this.b = dy2Var;
    }

    public static tv2 h1(IBinder iBinder) {
        if (iBinder == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener");
        return iInterfaceQueryLocalInterface instanceof tv2 ? (tv2) iInterfaceQueryLocalInterface : new sv2(iBinder);
    }

    @Override // defpackage.tv2
    public final void E() {
        dy2 dy2Var = this.b;
        if (dy2Var != null) {
            m81 m81Var = new m81(this.a);
            Parcel parcelI1 = dy2Var.i1();
            sq2.e(parcelI1, m81Var);
            dy2Var.n1(parcelI1, 4);
        }
    }

    @Override // defpackage.tv2
    public final void R0(int i) {
        dy2 dy2Var = this.b;
        if (dy2Var != null) {
            m81 m81Var = new m81(this.a);
            Parcel parcelI1 = dy2Var.i1();
            sq2.e(parcelI1, m81Var);
            parcelI1.writeInt(i);
            dy2Var.n1(parcelI1, 9);
        }
    }

    @Override // defpackage.tv2
    public final void a() {
        dy2 dy2Var = this.b;
        if (dy2Var != null) {
            m81 m81Var = new m81(this.a);
            Parcel parcelI1 = dy2Var.i1();
            sq2.e(parcelI1, m81Var);
            dy2Var.n1(parcelI1, 8);
        }
    }

    @Override // defpackage.tv2
    public final void d() {
        dy2 dy2Var = this.b;
        if (dy2Var != null) {
            m81 m81Var = new m81(this.a);
            Parcel parcelI1 = dy2Var.i1();
            sq2.e(parcelI1, m81Var);
            dy2Var.n1(parcelI1, 6);
        }
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        jy2 jy2Var;
        v3 v3Var = this.a;
        dy2 dy2Var = this.b;
        switch (i) {
            case 1:
                a();
                break;
            case 2:
                d();
                break;
            case 3:
                int i2 = parcel.readInt();
                sq2.b(parcel);
                R0(i2);
                break;
            case 4:
            case 8:
            case 11:
            case 15:
            case 20:
                break;
            case 5:
                E();
                break;
            case 6:
                w();
                break;
            case 7:
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder != null) {
                    strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.mediation.client.IMediationResponseMetadata");
                }
                sq2.b(parcel);
                break;
            case 9:
                parcel.readString();
                parcel.readString();
                sq2.b(parcel);
                break;
            case 10:
                IBinder strongBinder2 = parcel.readStrongBinder();
                if (strongBinder2 != null) {
                    strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeCustomTemplateAd");
                }
                parcel.readString();
                sq2.b(parcel);
                break;
            case 12:
                parcel.readString();
                sq2.b(parcel);
                break;
            case 13:
                if (dy2Var != null) {
                    m81 m81Var = new m81(v3Var);
                    Parcel parcelI1 = dy2Var.i1();
                    sq2.e(parcelI1, m81Var);
                    dy2Var.n1(parcelI1, 5);
                }
                break;
            case 14:
                sq2.b(parcel);
                break;
            case 16:
                IBinder strongBinder3 = parcel.readStrongBinder();
                if (strongBinder3 == null) {
                    jy2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = strongBinder3.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardItem");
                    jy2Var = iInterfaceQueryLocalInterface instanceof jy2 ? (jy2) iInterfaceQueryLocalInterface : new jy2(strongBinder3);
                }
                sq2.b(parcel);
                if (dy2Var != null) {
                    m81 m81Var2 = new m81(v3Var);
                    Parcel parcelM1 = jy2Var.m1(jy2Var.i1(), 1);
                    String string = parcelM1.readString();
                    parcelM1.recycle();
                    Parcel parcelM2 = jy2Var.m1(jy2Var.i1(), 2);
                    int i3 = parcelM2.readInt();
                    parcelM2.recycle();
                    iy2 iy2Var = new iy2(string, i3);
                    Parcel parcelI2 = dy2Var.i1();
                    sq2.e(parcelI2, m81Var2);
                    sq2.c(parcelI2, iy2Var);
                    dy2Var.n1(parcelI2, 7);
                }
                break;
            case 17:
                parcel.readInt();
                sq2.b(parcel);
                break;
            case 18:
                if (dy2Var != null) {
                    m81 m81Var3 = new m81(v3Var);
                    Parcel parcelI3 = dy2Var.i1();
                    sq2.e(parcelI3, m81Var3);
                    dy2Var.n1(parcelI3, 11);
                }
                break;
            case 19:
                sq2.b(parcel);
                break;
            case 21:
                parcel.readString();
                sq2.b(parcel);
                break;
            case 22:
                parcel.readInt();
                parcel.readString();
                sq2.b(parcel);
                break;
            case 23:
                sq2.b(parcel);
                break;
            case 24:
                sq2.b(parcel);
                break;
            case 25:
                if (dy2Var != null) {
                    m81 m81Var4 = new m81(v3Var);
                    Parcel parcelI4 = dy2Var.i1();
                    sq2.e(parcelI4, m81Var4);
                    dy2Var.n1(parcelI4, 13);
                }
                break;
            default:
                return false;
        }
        parcel2.writeNoException();
        return true;
    }

    @Override // defpackage.tv2
    public final void w() {
        dy2 dy2Var = this.b;
        if (dy2Var != null) {
            m81 m81Var = new m81(this.a);
            Parcel parcelI1 = dy2Var.i1();
            sq2.e(parcelI1, m81Var);
            dy2Var.n1(parcelI1, 3);
        }
    }

    @Override // defpackage.tv2
    public final void o0() {
    }

    @Override // defpackage.tv2
    public final void l0(j73 j73Var) {
    }

    @Override // defpackage.tv2
    public final void E0(String str, String str2) {
    }

    @Override // defpackage.tv2
    public final void p0(vt2 vt2Var, String str) {
    }

    @Override // defpackage.tv2
    public final void u(int i, String str) {
    }
}
