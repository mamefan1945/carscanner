package defpackage;

import android.location.Location;
import android.os.BadParcelableException;
import android.os.Binder;
import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class jj2 extends Binder implements IInterface {
    public final /* synthetic */ byte a;

    public jj2(String str, byte b) {
        this.a = b;
        switch (b) {
            case 1:
                attachInterface(this, str);
                break;
            case 2:
                attachInterface(this, str);
                break;
            case 3:
                attachInterface(this, str);
                break;
            case 4:
                attachInterface(this, str);
                break;
            default:
                attachInterface(this, str);
                break;
        }
    }

    @Override // android.os.IInterface
    public final IBinder asBinder() {
        byte b = this.a;
        return this;
    }

    public boolean g1(int i, Parcel parcel, Parcel parcel2) {
        boolean z = false;
        switch (i) {
            case 3:
                vj2.b(parcel);
                break;
            case 4:
                vj2.b(parcel);
                break;
            case 5:
            default:
                return false;
            case 6:
                vj2.b(parcel);
                break;
            case 7:
                vj2.b(parcel);
                break;
            case 8:
                vk2 vk2Var = (vk2) vj2.a(parcel, vk2.CREATOR);
                vj2.b(parcel);
                bk2 bk2Var = (bk2) this;
                bk2Var.c.post(new w23(bk2Var, vk2Var, (byte) 18, z));
                break;
            case 9:
                vj2.b(parcel);
                break;
        }
        parcel2.writeNoException();
        return true;
    }

    public boolean h1(int i, Parcel parcel, Parcel parcel2) {
        return false;
    }

    public boolean i1(Parcel parcel, int i) {
        if (i != 1) {
            if (i != 2) {
                return false;
            }
            ((a73) this).a();
            return true;
        }
        Location location = (Location) pz2.a(parcel, Location.CREATOR);
        pz2.c(parcel);
        ((a73) this).c.a().notifyListener(new r63(location));
        return true;
    }

    public abstract boolean j1(int i, Parcel parcel, Parcel parcel2);

    @Override // android.os.Binder
    public final boolean onTransact(int i, Parcel parcel, Parcel parcel2, int i2) {
        switch (this.a) {
            case 0:
                if (i <= 16777215) {
                    parcel.enforceInterface(getInterfaceDescriptor());
                } else if (super.onTransact(i, parcel, parcel2, i2)) {
                    return true;
                }
                return g1(i, parcel, parcel2);
            case 1:
                if (i <= 16777215) {
                    parcel.enforceInterface(getInterfaceDescriptor());
                } else if (super.onTransact(i, parcel, parcel2, i2)) {
                    return true;
                }
                return j1(i, parcel, parcel2);
            case 2:
                if (i <= 16777215) {
                    parcel.enforceInterface(getInterfaceDescriptor());
                } else if (super.onTransact(i, parcel, parcel2, i2)) {
                    return true;
                }
                return h1(i, parcel, parcel2);
            case 3:
                if (i <= 16777215) {
                    parcel.enforceInterface(getInterfaceDescriptor());
                } else if (super.onTransact(i, parcel, parcel2, i2)) {
                    return true;
                }
                return i1(parcel, i);
            case 4:
                if (i <= 16777215) {
                    parcel.enforceInterface(getInterfaceDescriptor());
                } else if (super.onTransact(i, parcel, parcel2, i2)) {
                    return true;
                }
                return h1(i, parcel, parcel2);
            default:
                if (i <= 16777215) {
                    parcel.enforceInterface(getInterfaceDescriptor());
                } else if (super.onTransact(i, parcel, parcel2, i2)) {
                    return true;
                }
                h23 h23Var = (h23) this;
                if (i != 1) {
                    return false;
                }
                Parcelable.Creator creator = Bundle.CREATOR;
                int i3 = kv2.zza;
                Bundle bundle = (Bundle) (parcel.readInt() == 0 ? null : (Parcelable) creator.createFromParcel(parcel));
                int iDataAvail = parcel.dataAvail();
                if (iDataAvail <= 0) {
                    h23Var.k1(bundle);
                    parcel2.writeNoException();
                    return true;
                }
                StringBuilder sb = new StringBuilder(String.valueOf(iDataAvail).length() + 45);
                sb.append("Parcel data not fully consumed, unread size: ");
                sb.append(iDataAvail);
                throw new BadParcelableException(sb.toString());
        }
    }
}
