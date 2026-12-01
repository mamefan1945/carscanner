package defpackage;

import android.app.PendingIntent;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k83 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<k83> CREATOR = new eo2((byte) 11);
    public final int a;
    public final e83 b;
    public final cn3 c;
    public final qm3 d;
    public final PendingIntent e;
    public final dk3 f;
    public final String g;

    public k83(int i, e83 e83Var, IBinder iBinder, IBinder iBinder2, PendingIntent pendingIntent, IBinder iBinder3, String str) {
        cn3 um3Var;
        qm3 fm3Var;
        this.a = i;
        this.b = e83Var;
        dk3 zi3Var = null;
        if (iBinder != null) {
            int i2 = ym3.b;
            IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.location.ILocationListener");
            um3Var = iInterfaceQueryLocalInterface instanceof cn3 ? (cn3) iInterfaceQueryLocalInterface : new um3(iBinder, "com.google.android.gms.location.ILocationListener", (byte) 2);
        } else {
            um3Var = null;
        }
        this.c = um3Var;
        this.e = pendingIntent;
        if (iBinder2 != null) {
            int i3 = lm3.b;
            IInterface iInterfaceQueryLocalInterface2 = iBinder2.queryLocalInterface("com.google.android.gms.location.ILocationCallback");
            fm3Var = iInterfaceQueryLocalInterface2 instanceof qm3 ? (qm3) iInterfaceQueryLocalInterface2 : new fm3(iBinder2, "com.google.android.gms.location.ILocationCallback", (byte) 2);
        } else {
            fm3Var = null;
        }
        this.d = fm3Var;
        if (iBinder3 != null) {
            IInterface iInterfaceQueryLocalInterface3 = iBinder3.queryLocalInterface("com.google.android.gms.location.internal.IFusedLocationProviderCallback");
            zi3Var = iInterfaceQueryLocalInterface3 instanceof dk3 ? (dk3) iInterfaceQueryLocalInterface3 : new zi3(iBinder3);
        }
        this.f = zi3Var;
        this.g = str;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.r(parcel, 2, this.b, i);
        cn3 cn3Var = this.c;
        aj2.p(parcel, 3, cn3Var == null ? null : cn3Var.asBinder());
        aj2.r(parcel, 4, this.e, i);
        qm3 qm3Var = this.d;
        aj2.p(parcel, 5, qm3Var == null ? null : qm3Var.asBinder());
        dk3 dk3Var = this.f;
        aj2.p(parcel, 6, dk3Var != null ? dk3Var.asBinder() : null);
        aj2.s(parcel, 8, this.g);
        aj2.A(parcel, iZ);
    }
}
