package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import android.os.Process;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import java.util.ArrayList;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m73 extends AbstractSafeParcelable {
    public final int a;
    public final String b;
    public final String c;
    public final String d;
    public final z93 e;
    public final m73 f;
    public static final i43 zza = new i43();
    public static final Parcelable.Creator<m73> CREATOR = new eo2(13);

    static {
        Process.myUid();
        Process.myPid();
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r7v0, types: [java.util.ArrayList] */
    /* JADX WARN: Type inference failed for: r7v1, types: [java.util.List] */
    /* JADX WARN: Type inference failed for: r7v2 */
    /* JADX WARN: Type inference failed for: r7v3 */
    /* JADX WARN: Type inference failed for: r7v4, types: [ba3, java.lang.Object] */
    /* JADX WARN: Type inference failed for: r7v5 */
    public m73(int i, String str, String str2, String str3, ArrayList arrayList, m73 m73Var) {
        str.getClass();
        if (m73Var != null && m73Var.f != null) {
            jj1.h("Failed requirement.");
            throw null;
        }
        this.a = i;
        this.b = str;
        this.c = str2;
        this.d = str3 == null ? m73Var != null ? m73Var.d : null : str3;
        if (arrayList == 0) {
            arrayList = m73Var != null ? m73Var.e : 0;
            if (arrayList == 0) {
                u93 u93Var = z93.b;
                arrayList = ba3.e;
                arrayList.getClass();
            }
        }
        z93 z93VarJ = z93.j(arrayList);
        z93VarJ.getClass();
        this.e = z93VarJ;
        this.f = m73Var;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof m73)) {
            return false;
        }
        m73 m73Var = (m73) obj;
        return this.a == m73Var.a && im0.c(this.b, m73Var.b) && im0.c(this.c, m73Var.c) && im0.c(this.d, m73Var.d) && im0.c(this.f, m73Var.f) && im0.c(this.e, m73Var.e);
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Integer.valueOf(this.a), this.b, this.c, this.d, this.f});
    }

    public final String toString() {
        String str = this.b;
        int length = str.length() + 18;
        String str2 = this.c;
        StringBuilder sb = new StringBuilder(length + (str2 != null ? str2.length() : 0));
        sb.append(this.a);
        sb.append("/");
        sb.append(str);
        if (str2 != null) {
            sb.append("[");
            if (str2.startsWith(str)) {
                sb.append((CharSequence) str2, str.length(), str2.length());
            } else {
                sb.append(str2);
            }
            sb.append("]");
        }
        String str3 = this.d;
        if (str3 != null) {
            sb.append("/");
            sb.append(Integer.toHexString(str3.hashCode()));
        }
        return sb.toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        parcel.getClass();
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.s(parcel, 3, this.b);
        aj2.s(parcel, 4, this.c);
        aj2.s(parcel, 6, this.d);
        aj2.r(parcel, 7, this.f, i);
        aj2.v(parcel, 8, this.e);
        aj2.A(parcel, iZ);
    }
}
