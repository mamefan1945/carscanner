package defpackage;

import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yi3 extends bj2 {
    public final IObjectWrapper s1(m81 m81Var, String str, int i) {
        Parcel parcelI1 = i1();
        yz2.b(parcelI1, m81Var);
        parcelI1.writeString(str);
        parcelI1.writeInt(i);
        return kr2.c(g1(parcelI1, 2));
    }

    public final IObjectWrapper t1(m81 m81Var, String str, int i) {
        Parcel parcelI1 = i1();
        yz2.b(parcelI1, m81Var);
        parcelI1.writeString(str);
        parcelI1.writeInt(i);
        return kr2.c(g1(parcelI1, 4));
    }

    public final IObjectWrapper u1(m81 m81Var, String str, int i, m81 m81Var2) {
        Parcel parcelI1 = i1();
        yz2.b(parcelI1, m81Var);
        parcelI1.writeString(str);
        parcelI1.writeInt(i);
        yz2.b(parcelI1, m81Var2);
        return kr2.c(g1(parcelI1, 8));
    }
}
