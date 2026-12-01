package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ke1 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<ke1> CREATOR = new ro2((byte) 16);
    public final boolean a;
    public final x13 b;
    public final IBinder c;

    public ke1(boolean z, IBinder iBinder, IBinder iBinder2) {
        x13 n13Var;
        this.a = z;
        if (iBinder != null) {
            int i = tq2.b;
            IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAppEventListener");
            n13Var = iInterfaceQueryLocalInterface instanceof x13 ? (x13) iInterfaceQueryLocalInterface : new n13(iBinder);
        } else {
            n13Var = null;
        }
        this.b = n13Var;
        this.c = iBinder2;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a ? 1 : 0);
        x13 x13Var = this.b;
        aj2.p(parcel, 2, x13Var == null ? null : x13Var.asBinder());
        aj2.p(parcel, 3, this.c);
        aj2.A(parcel, iZ);
    }
}
