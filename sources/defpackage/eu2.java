package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class eu2 extends rq2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ ao b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public eu2(ao aoVar, byte b) {
        super("com.google.android.gms.ads.internal.formats.client.IOnCustomClickListener");
        this.a = b;
        switch (b) {
            case 1:
                this.b = aoVar;
                super("com.google.android.gms.ads.internal.formats.client.IOnCustomTemplateAdLoadedListener");
                break;
            default:
                this.b = aoVar;
                break;
        }
    }

    private final boolean h1(int i, Parcel parcel, Parcel parcel2) {
        vt2 vt2Var;
        k11 k11Var;
        if (i != 1) {
            return false;
        }
        IBinder strongBinder = parcel.readStrongBinder();
        if (strongBinder == null) {
            vt2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeCustomTemplateAd");
            vt2Var = iInterfaceQueryLocalInterface instanceof vt2 ? (vt2) iInterfaceQueryLocalInterface : new vt2(strongBinder);
        }
        String string = parcel.readString();
        sq2.b(parcel);
        ao aoVar = this.b;
        o73 o73Var = (o73) aoVar.c;
        if (o73Var != null) {
            synchronized (aoVar) {
                k11Var = (k11) aoVar.d;
                if (k11Var == null) {
                    k11Var = new k11(vt2Var);
                    aoVar.d = k11Var;
                }
            }
            ao aoVar2 = (ao) o73Var.b;
            aoVar2.getClass();
            try {
                ((tv2) aoVar2.b).p0((vt2) k11Var.b, string);
            } catch (RemoteException e) {
                li3.g("#007 Could not call remote method.", e);
            }
        }
        parcel2.writeNoException();
        return true;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        vt2 vt2Var;
        k11 k11Var;
        switch (this.a) {
            case 0:
                return h1(i, parcel, parcel2);
            default:
                if (i != 1) {
                    return false;
                }
                IBinder strongBinder = parcel.readStrongBinder();
                String str = null;
                if (strongBinder == null) {
                    vt2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeCustomTemplateAd");
                    vt2Var = iInterfaceQueryLocalInterface instanceof vt2 ? (vt2) iInterfaceQueryLocalInterface : new vt2(strongBinder);
                }
                sq2.b(parcel);
                ao aoVar = this.b;
                o73 o73Var = (o73) aoVar.b;
                synchronized (aoVar) {
                    k11Var = (k11) aoVar.d;
                    if (k11Var == null) {
                        k11Var = new k11(vt2Var);
                        aoVar.d = k11Var;
                    }
                    break;
                }
                ao aoVar2 = (ao) o73Var.b;
                aoVar2.getClass();
                e03.e("#008 Must be called on the main UI thread.");
                try {
                    vt2 vt2Var2 = (vt2) k11Var.b;
                    Parcel parcelM1 = vt2Var2.m1(vt2Var2.i1(), 4);
                    String string = parcelM1.readString();
                    parcelM1.recycle();
                    str = string;
                } catch (RemoteException e) {
                    li3.d("", e);
                }
                li3.b("Adapter called onAdLoaded with template id ".concat(String.valueOf(str)));
                aoVar2.d = k11Var;
                try {
                    ((tv2) aoVar2.b).w();
                    break;
                } catch (RemoteException e2) {
                    li3.g("#007 Could not call remote method.", e2);
                }
                parcel2.writeNoException();
                return true;
        }
    }
}
