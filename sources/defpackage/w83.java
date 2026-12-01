package defpackage;

import android.app.PendingIntent;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w83 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<w83> CREATOR = new eo2((byte) 12);
    public final z93 a;
    public final PendingIntent b;
    public final String c;

    public w83(List list, PendingIntent pendingIntent, String str) {
        z93 z93VarJ;
        if (list == null) {
            u93 u93Var = z93.b;
            z93VarJ = ba3.e;
        } else {
            z93VarJ = z93.j(list);
        }
        this.a = z93VarJ;
        this.b = pendingIntent;
        this.c = str;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.t(parcel, 1, this.a);
        aj2.r(parcel, 2, this.b, i);
        aj2.s(parcel, 3, this.c);
        aj2.A(parcel, iZ);
    }
}
