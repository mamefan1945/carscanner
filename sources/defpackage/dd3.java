package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import com.google.android.gms.location.DeviceOrientationRequest;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dd3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<dd3> CREATOR;
    public static final List d = Collections.EMPTY_LIST;
    public static final DeviceOrientationRequest e;
    public final DeviceOrientationRequest a;
    public final List b;
    public final String c;

    static {
        new StringBuilder(String.valueOf(DeviceOrientationRequest.OUTPUT_PERIOD_DEFAULT).length() + 102).append("Invalid interval: 20000 should be greater than or equal to 0. Note: Long.MAX_VALUE is not a valid interval.");
        e = new DeviceOrientationRequest(DeviceOrientationRequest.OUTPUT_PERIOD_DEFAULT, false);
        CREATOR = new eo2((byte) 17);
    }

    public dd3(DeviceOrientationRequest deviceOrientationRequest, List list, String str) {
        this.a = deviceOrientationRequest;
        this.b = list;
        this.c = str;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof dd3)) {
            return false;
        }
        dd3 dd3Var = (dd3) obj;
        return d72.i(this.a, dd3Var.a) && d72.i(this.b, dd3Var.b) && d72.i(this.c, dd3Var.c);
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        String strValueOf = String.valueOf(this.a);
        String strValueOf2 = String.valueOf(this.b);
        int length = strValueOf.length();
        int length2 = strValueOf2.length();
        String str = this.c;
        StringBuilder sb = new StringBuilder(length + 68 + length2 + 7 + String.valueOf(str).length() + 2);
        sb.append("DeviceOrientationRequestInternal[deviceOrientationRequest=");
        sb.append(strValueOf);
        sb.append(", clients=");
        sb.append(strValueOf2);
        sb.append(", tag='");
        sb.append(str);
        sb.append("']");
        return sb.toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.r(parcel, 1, this.a, i);
        aj2.v(parcel, 2, this.b);
        aj2.s(parcel, 3, this.c);
        aj2.A(parcel, iZ);
    }
}
