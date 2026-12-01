package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.internal.IAccountAccessor;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fl2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<fl2> CREATOR = new tl3((byte) 21);
    public final int a;
    public final IBinder b;
    public final ConnectionResult c;
    public final boolean d;
    public final boolean e;

    public fl2(int i, IBinder iBinder, ConnectionResult connectionResult, boolean z, boolean z2) {
        this.a = i;
        this.b = iBinder;
        this.c = connectionResult;
        this.d = z;
        this.e = z2;
    }

    public final boolean equals(Object obj) {
        Object ol3Var;
        if (obj == null) {
            return false;
        }
        if (this != obj) {
            if (!(obj instanceof fl2)) {
                return false;
            }
            fl2 fl2Var = (fl2) obj;
            if (!this.c.equals(fl2Var.c)) {
                return false;
            }
            Object ol3Var2 = null;
            IBinder iBinder = this.b;
            if (iBinder == null) {
                ol3Var = null;
            } else {
                int i = g1.b;
                IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.common.internal.IAccountAccessor");
                ol3Var = iInterfaceQueryLocalInterface instanceof IAccountAccessor ? (IAccountAccessor) iInterfaceQueryLocalInterface : new ol3(iBinder, "com.google.android.gms.common.internal.IAccountAccessor", (byte) 1);
            }
            IBinder iBinder2 = fl2Var.b;
            if (iBinder2 != null) {
                int i2 = g1.b;
                IInterface iInterfaceQueryLocalInterface2 = iBinder2.queryLocalInterface("com.google.android.gms.common.internal.IAccountAccessor");
                ol3Var2 = iInterfaceQueryLocalInterface2 instanceof IAccountAccessor ? (IAccountAccessor) iInterfaceQueryLocalInterface2 : new ol3(iBinder2, "com.google.android.gms.common.internal.IAccountAccessor", (byte) 1);
            }
            if (!d72.i(ol3Var, ol3Var2)) {
                return false;
            }
        }
        return true;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.p(parcel, 2, this.b);
        aj2.r(parcel, 3, this.c, i);
        aj2.x(parcel, 4, 4);
        parcel.writeInt(this.d ? 1 : 0);
        aj2.x(parcel, 5, 4);
        parcel.writeInt(this.e ? 1 : 0);
        aj2.A(parcel, iZ);
    }
}
