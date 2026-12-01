package androidx.versionedparcelable;

import android.os.Parcel;
import android.os.Parcelable;
import defpackage.qh;
import defpackage.ua2;
import defpackage.va2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ParcelImpl implements Parcelable {
    public static final Parcelable.Creator<ParcelImpl> CREATOR = new qh(11);
    public final va2 a;

    public ParcelImpl(Parcel parcel) {
        this.a = new ua2(parcel).h();
    }

    @Override // android.os.Parcelable
    public final int describeContents() {
        return 0;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        new ua2(parcel).l(this.a);
    }

    public ParcelImpl(va2 va2Var) {
        this.a = va2Var;
    }
}
