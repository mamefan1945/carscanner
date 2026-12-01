package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import androidx.constraintlayout.core.motion.utils.TypedValues;
import com.android.billingclient.api.d;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bo2 extends bj2 implements qo2 {
    public final void A1(String str, Bundle bundle, su2 su2Var) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(21);
        parcelO1.writeString(str);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        parcelO1.writeStrongBinder(su2Var);
        r1(parcelO1, 1501);
    }

    public final void B1(String str, Bundle bundle, su2 su2Var) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(22);
        parcelO1.writeString(str);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        parcelO1.writeStrongBinder(su2Var);
        r1(parcelO1, 1801);
    }

    public final void C1(String str, Bundle bundle, ev2 ev2Var) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(21);
        parcelO1.writeString(str);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        parcelO1.writeStrongBinder(ev2Var);
        r1(parcelO1, 1601);
    }

    public final void D1(String str, Bundle bundle, d dVar) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(18);
        parcelO1.writeString(str);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        parcelO1.writeStrongBinder(dVar);
        q1(parcelO1, 1301);
    }

    public final void E1(String str, Bundle bundle, ev2 ev2Var) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(22);
        parcelO1.writeString(str);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        parcelO1.writeStrongBinder(ev2Var);
        r1(parcelO1, 1901);
    }

    public final void F1(String str, Bundle bundle, su2 su2Var) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(21);
        parcelO1.writeString(str);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        parcelO1.writeStrongBinder(su2Var);
        r1(parcelO1, 1401);
    }

    public final void G1(String str, Bundle bundle, su2 su2Var) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(24);
        parcelO1.writeString(str);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        parcelO1.writeStrongBinder(su2Var);
        r1(parcelO1, 1701);
    }

    public final void H1(String str, Bundle bundle, ev2 ev2Var) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(12);
        parcelO1.writeString(str);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        parcelO1.writeStrongBinder(ev2Var);
        q1(parcelO1, 1201);
    }

    public final int s1(int i, String str, String str2, Bundle bundle) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(i);
        parcelO1.writeString(str);
        parcelO1.writeString(str2);
        int i2 = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        Parcel parcelP1 = p1(parcelO1, 10);
        int i3 = parcelP1.readInt();
        parcelP1.recycle();
        return i3;
    }

    public final Bundle t1(String str, String str2, Bundle bundle) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(9);
        parcelO1.writeString(str);
        parcelO1.writeString(str2);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        Parcel parcelP1 = p1(parcelO1, TypedValues.Custom.TYPE_COLOR);
        Parcelable.Creator creator = Bundle.CREATOR;
        Bundle bundle2 = (Bundle) np2.a(parcelP1);
        parcelP1.recycle();
        return bundle2;
    }

    public final Bundle u1(String str, String str2, Bundle bundle) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(9);
        parcelO1.writeString(str);
        parcelO1.writeString(str2);
        int i = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        Parcel parcelP1 = p1(parcelO1, 12);
        Parcelable.Creator creator = Bundle.CREATOR;
        Bundle bundle2 = (Bundle) np2.a(parcelP1);
        parcelP1.recycle();
        return bundle2;
    }

    public final Bundle v1(String str, String str2, String str3) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(3);
        parcelO1.writeString(str);
        parcelO1.writeString(str2);
        parcelO1.writeString(str3);
        parcelO1.writeString(null);
        Parcel parcelP1 = p1(parcelO1, 3);
        Parcelable.Creator creator = Bundle.CREATOR;
        Bundle bundle = (Bundle) np2.a(parcelP1);
        parcelP1.recycle();
        return bundle;
    }

    public final Bundle w1(int i, String str, String str2, String str3, Bundle bundle) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(i);
        parcelO1.writeString(str);
        parcelO1.writeString(str2);
        parcelO1.writeString(str3);
        parcelO1.writeString(null);
        int i2 = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        Parcel parcelP1 = p1(parcelO1, 8);
        Parcelable.Creator creator = Bundle.CREATOR;
        Bundle bundle2 = (Bundle) np2.a(parcelP1);
        parcelP1.recycle();
        return bundle2;
    }

    public final Bundle x1(String str, String str2, String str3) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(3);
        parcelO1.writeString(str);
        parcelO1.writeString(str2);
        parcelO1.writeString(str3);
        Parcel parcelP1 = p1(parcelO1, 4);
        Parcelable.Creator creator = Bundle.CREATOR;
        Bundle bundle = (Bundle) np2.a(parcelP1);
        parcelP1.recycle();
        return bundle;
    }

    public final Bundle y1(int i, String str, String str2, String str3, Bundle bundle) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(i);
        parcelO1.writeString(str);
        parcelO1.writeString(str2);
        parcelO1.writeString(str3);
        int i2 = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        Parcel parcelP1 = p1(parcelO1, 11);
        Parcelable.Creator creator = Bundle.CREATOR;
        Bundle bundle2 = (Bundle) np2.a(parcelP1);
        parcelP1.recycle();
        return bundle2;
    }

    public final Bundle z1(int i, String str, String str2, Bundle bundle, Bundle bundle2) {
        Parcel parcelO1 = o1();
        parcelO1.writeInt(i);
        parcelO1.writeString(str);
        parcelO1.writeString(str2);
        int i2 = np2.zza;
        parcelO1.writeInt(1);
        bundle.writeToParcel(parcelO1, 0);
        parcelO1.writeInt(1);
        bundle2.writeToParcel(parcelO1, 0);
        Parcel parcelP1 = p1(parcelO1, TypedValues.Custom.TYPE_FLOAT);
        Parcelable.Creator creator = Bundle.CREATOR;
        Bundle bundle3 = (Bundle) np2.a(parcelP1);
        parcelP1.recycle();
        return bundle3;
    }
}
