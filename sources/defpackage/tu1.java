package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.material.sidesheet.SideSheetBehavior;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tu1 extends f {
    public static final Parcelable.Creator<tu1> CREATOR = new e((byte) 15);
    public final int b;

    public tu1(Parcel parcel, ClassLoader classLoader) {
        super(parcel, classLoader);
        this.b = parcel.readInt();
    }

    @Override // defpackage.f, android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        super.writeToParcel(parcel, i);
        parcel.writeInt(this.b);
    }

    public tu1(Parcelable parcelable, SideSheetBehavior sideSheetBehavior) {
        super(parcelable);
        this.b = sideSheetBehavior.h;
    }
}
