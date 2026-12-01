package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mm2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<mm2> CREATOR = new qh((byte) 25);
    public final boolean a;
    public final m73 b;

    public mm2(boolean z, m73 m73Var) {
        this.a = z;
        this.b = m73Var;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof mm2)) {
            return false;
        }
        mm2 mm2Var = (mm2) obj;
        return this.a == mm2Var.a && d72.i(this.b, mm2Var.b);
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Boolean.valueOf(this.a)});
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append("LocationAvailabilityRequest[");
        if (this.a) {
            sb.append("bypass, ");
        }
        m73 m73Var = this.b;
        if (m73Var != null) {
            sb.append("impersonation=");
            sb.append(m73Var);
            sb.append(", ");
        }
        sb.setLength(sb.length() - 2);
        sb.append(']');
        return sb.toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a ? 1 : 0);
        aj2.r(parcel, 2, this.b, i);
        aj2.A(parcel, iZ);
    }
}
