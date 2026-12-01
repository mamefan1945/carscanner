package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ff3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<ff3> CREATOR = new eo2((byte) 19);
    public final int a;
    public final dd3 b;
    public final sl3 c;
    public final dk3 d;

    public ff3(int i, dd3 dd3Var, IBinder iBinder, IBinder iBinder2) {
        sl3 fk3Var;
        this.a = i;
        this.b = dd3Var;
        dk3 zi3Var = null;
        if (iBinder == null) {
            fk3Var = null;
        } else {
            int i2 = al3.b;
            IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.location.IDeviceOrientationListener");
            fk3Var = iInterfaceQueryLocalInterface instanceof sl3 ? (sl3) iInterfaceQueryLocalInterface : new fk3(iBinder, "com.google.android.gms.location.IDeviceOrientationListener", (byte) 2);
        }
        this.c = fk3Var;
        if (iBinder2 != null) {
            IInterface iInterfaceQueryLocalInterface2 = iBinder2.queryLocalInterface("com.google.android.gms.location.internal.IFusedLocationProviderCallback");
            zi3Var = iInterfaceQueryLocalInterface2 instanceof dk3 ? (dk3) iInterfaceQueryLocalInterface2 : new zi3(iBinder2);
        }
        this.d = zi3Var;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.r(parcel, 2, this.b, i);
        sl3 sl3Var = this.c;
        aj2.p(parcel, 3, sl3Var == null ? null : sl3Var.asBinder());
        dk3 dk3Var = this.d;
        aj2.p(parcel, 4, dk3Var != null ? dk3Var.asBinder() : null);
        aj2.A(parcel, iZ);
    }
}
