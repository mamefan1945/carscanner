package com.google.android.gms.location;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.ro2;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GeofencingRequest extends AbstractSafeParcelable {
    public static final Parcelable.Creator<GeofencingRequest> CREATOR = new ro2(24);
    public static final int INITIAL_TRIGGER_DWELL = 4;
    public static final int INITIAL_TRIGGER_ENTER = 1;
    public static final int INITIAL_TRIGGER_EXIT = 2;
    public final List a;
    public final int b;
    public final String c;

    public GeofencingRequest(ArrayList arrayList, int i, String str) {
        this.a = arrayList;
        this.b = i;
        this.c = str;
    }

    public List<Geofence> getGeofences() {
        return new ArrayList(this.a);
    }

    public int getInitialTrigger() {
        return this.b;
    }

    public final String toString() {
        String strValueOf = String.valueOf(this.a);
        int length = strValueOf.length();
        int i = this.b;
        StringBuilder sb = new StringBuilder(length + 45 + String.valueOf(i).length() + 1);
        sb.append("GeofencingRequest[geofences=");
        sb.append(strValueOf);
        sb.append(", initialTrigger=");
        sb.append(i);
        sb.append("]");
        return sb.toString();
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.v(parcel, 1, this.a);
        int initialTrigger = getInitialTrigger();
        aj2.x(parcel, 2, 4);
        parcel.writeInt(initialTrigger);
        aj2.s(parcel, 4, this.c);
        aj2.A(parcel, iZ);
    }
}
