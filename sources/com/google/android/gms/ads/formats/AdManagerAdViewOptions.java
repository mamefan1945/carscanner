package com.google.android.gms.ads.formats;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.ro2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AdManagerAdViewOptions extends AbstractSafeParcelable {
    public static final Parcelable.Creator<AdManagerAdViewOptions> CREATOR = new ro2((byte) 6);
    public final boolean a;

    public AdManagerAdViewOptions(boolean z) {
        this.a = z;
    }

    public boolean getManualImpressionsEnabled() {
        return this.a;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        boolean manualImpressionsEnabled = getManualImpressionsEnabled();
        aj2.x(parcel, 1, 4);
        parcel.writeInt(manualImpressionsEnabled ? 1 : 0);
        aj2.A(parcel, iZ);
    }
}
