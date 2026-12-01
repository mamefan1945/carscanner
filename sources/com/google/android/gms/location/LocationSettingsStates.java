package com.google.android.gms.location;

import android.content.Intent;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.nr2;
import defpackage.qh;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LocationSettingsStates extends AbstractSafeParcelable {
    public static final Parcelable.Creator<LocationSettingsStates> CREATOR = new qh(29);
    public final boolean a;
    public final boolean b;
    public final boolean c;
    public final boolean d;
    public final boolean e;
    public final boolean f;

    public LocationSettingsStates(boolean z, boolean z2, boolean z3, boolean z4, boolean z5, boolean z6) {
        this.a = z;
        this.b = z2;
        this.c = z3;
        this.d = z4;
        this.e = z5;
        this.f = z6;
    }

    public static LocationSettingsStates fromIntent(Intent intent) {
        return (LocationSettingsStates) nr2.a(intent, "com.google.android.gms.location.LOCATION_SETTINGS_STATES", CREATOR);
    }

    public boolean isBlePresent() {
        return this.f;
    }

    public boolean isBleUsable() {
        return this.c;
    }

    public boolean isGpsPresent() {
        return this.d;
    }

    public boolean isGpsUsable() {
        return this.a;
    }

    public boolean isLocationPresent() {
        return this.d || this.e;
    }

    public boolean isLocationUsable() {
        return this.a || this.b;
    }

    public boolean isNetworkLocationPresent() {
        return this.e;
    }

    public boolean isNetworkLocationUsable() {
        return this.b;
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        boolean zIsGpsUsable = isGpsUsable();
        aj2.x(parcel, 1, 4);
        parcel.writeInt(zIsGpsUsable ? 1 : 0);
        boolean zIsNetworkLocationUsable = isNetworkLocationUsable();
        aj2.x(parcel, 2, 4);
        parcel.writeInt(zIsNetworkLocationUsable ? 1 : 0);
        boolean zIsBleUsable = isBleUsable();
        aj2.x(parcel, 3, 4);
        parcel.writeInt(zIsBleUsable ? 1 : 0);
        boolean zIsGpsPresent = isGpsPresent();
        aj2.x(parcel, 4, 4);
        parcel.writeInt(zIsGpsPresent ? 1 : 0);
        boolean zIsNetworkLocationPresent = isNetworkLocationPresent();
        aj2.x(parcel, 5, 4);
        parcel.writeInt(zIsNetworkLocationPresent ? 1 : 0);
        boolean zIsBlePresent = isBlePresent();
        aj2.x(parcel, 6, 4);
        parcel.writeInt(zIsBlePresent ? 1 : 0);
        aj2.A(parcel, iZ);
    }
}
