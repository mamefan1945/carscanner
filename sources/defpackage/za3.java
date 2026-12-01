package defpackage;

import android.os.IBinder;
import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class za3 extends rq2 implements rt2 {
    public static final /* synthetic */ int a = 0;

    @Override // defpackage.rt2
    public final IObjectWrapper A(String str) {
        return null;
    }

    @Override // defpackage.rt2
    public final synchronized void e0(m81 m81Var) {
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        switch (i) {
            case 1:
                parcel.readString();
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 2:
                parcel.readString();
                sq2.b(parcel);
                parcel2.writeNoException();
                parcel2.writeStrongBinder(null);
                return true;
            case 3:
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 4:
                parcel2.writeNoException();
                return true;
            case 5:
                m81.k1(parcel.readStrongBinder());
                parcel.readInt();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 6:
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 7:
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 8:
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder != null) {
                    strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.IMediaContent");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 9:
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                synchronized (this) {
                }
                parcel2.writeNoException();
                return true;
            default:
                return false;
        }
    }

    @Override // defpackage.rt2
    public final void b() {
    }

    @Override // defpackage.rt2
    public final void x0() {
    }

    @Override // defpackage.rt2
    public final void K0(m81 m81Var) {
    }

    @Override // defpackage.rt2
    public final void Z(IObjectWrapper iObjectWrapper) {
    }

    @Override // defpackage.rt2
    public final void f1(m81 m81Var) {
    }

    @Override // defpackage.rt2
    public final void Y(m81 m81Var, String str) {
    }

    @Override // defpackage.rt2
    public final void f0(m81 m81Var, int i) {
    }
}
