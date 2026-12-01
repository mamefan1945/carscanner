package defpackage;

import android.os.Parcel;
import android.os.Parcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ew1 extends f {
    public static final Parcelable.Creator<ew1> CREATOR = new e((byte) 16);
    public boolean b;
    public int c;

    public ew1(Parcel parcel) {
        super(parcel, null);
        this.b = parcel.readInt() != 0;
        this.c = parcel.readInt();
    }

    @Override // defpackage.f, android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        super.writeToParcel(parcel, i);
        parcel.writeInt(this.b ? 1 : 0);
        parcel.writeInt(this.c);
    }
}
