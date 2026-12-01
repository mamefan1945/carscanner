package com.google.android.gms.location;

import android.content.Intent;
import android.location.Location;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import android.os.SystemClock;
import com.google.android.gms.common.internal.ReflectedParcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.b93;
import defpackage.co2;
import defpackage.d72;
import defpackage.e1;
import defpackage.m2;
import defpackage.nr2;
import defpackage.qf;
import defpackage.qh;
import java.text.DecimalFormat;
import java.text.SimpleDateFormat;
import java.util.Arrays;
import java.util.Collections;
import java.util.Date;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LocationResult extends AbstractSafeParcelable implements ReflectedParcelable {
    public final List a;
    public static final List b = Collections.EMPTY_LIST;
    public static final Parcelable.Creator<LocationResult> CREATOR = new qh((byte) 27);

    public LocationResult(List list) {
        this.a = list;
    }

    public static LocationResult create(List<Location> list) {
        if (list == null) {
            list = b;
        }
        return new LocationResult(list);
    }

    public static LocationResult extractResult(Intent intent) {
        if (!hasResult(intent)) {
            return null;
        }
        LocationResult locationResult = (LocationResult) nr2.a(intent, "com.google.android.gms.location.EXTRA_LOCATION_RESULT_BYTES", CREATOR);
        return locationResult == null ? (LocationResult) intent.getParcelableExtra("com.google.android.gms.location.EXTRA_LOCATION_RESULT") : locationResult;
    }

    public static boolean hasResult(Intent intent) {
        if (intent == null) {
            return false;
        }
        return intent.hasExtra("com.google.android.gms.location.EXTRA_LOCATION_RESULT") || intent.hasExtra("com.google.android.gms.location.EXTRA_LOCATION_RESULT_BYTES");
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof LocationResult)) {
            return false;
        }
        List list = ((LocationResult) obj).a;
        int i = Build.VERSION.SDK_INT;
        List<Location> list2 = this.a;
        if (i >= 31) {
            return list2.equals(list);
        }
        if (list2.size() != list.size()) {
            return false;
        }
        Iterator it = list.iterator();
        for (Location location : list2) {
            Location location2 = (Location) it.next();
            if (Double.compare(location.getLatitude(), location2.getLatitude()) != 0 || Double.compare(location.getLongitude(), location2.getLongitude()) != 0 || location.getTime() != location2.getTime() || location.getElapsedRealtimeNanos() != location2.getElapsedRealtimeNanos() || !d72.i(location.getProvider(), location2.getProvider())) {
                return false;
            }
        }
        return true;
    }

    public Location getLastLocation() {
        List list = this.a;
        int size = list.size();
        if (size == 0) {
            return null;
        }
        return (Location) list.get(size - 1);
    }

    public List<Location> getLocations() {
        return this.a;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{this.a});
    }

    public final String toString() {
        String string;
        boolean zG;
        boolean zH;
        float fC;
        boolean zI;
        float F;
        StringBuilder sb = new StringBuilder("LocationResult");
        DecimalFormat decimalFormat = co2.a;
        List<Location> list = this.a;
        int i = 100;
        sb.ensureCapacity(list.size() * 100);
        sb.append("[");
        boolean z = false;
        for (Location location : list) {
            DecimalFormat decimalFormat2 = co2.b;
            sb.ensureCapacity(i);
            if (location == null) {
                sb.append((String) null);
            } else {
                sb.append("{");
                sb.append(location.getProvider());
                sb.append(", ");
                int i2 = Build.VERSION.SDK_INT;
                if (i2 >= 31 ? m2.d(location) : location.isFromMockProvider()) {
                    sb.append("mock, ");
                }
                DecimalFormat decimalFormat3 = co2.a;
                sb.append(decimalFormat3.format(location.getLatitude()));
                sb.append(",");
                sb.append(decimalFormat3.format(location.getLongitude()));
                if (location.hasAccuracy()) {
                    sb.append("±");
                    sb.append(decimalFormat2.format(location.getAccuracy()));
                    sb.append("m");
                }
                boolean zHasAltitude = location.hasAltitude();
                float fQ = qf.HUE_RED;
                if (zHasAltitude) {
                    sb.append(", alt=");
                    sb.append(decimalFormat2.format(location.getAltitude()));
                    if (i2 >= 26) {
                        zI = e1.I(location);
                    } else {
                        Bundle extras = location.getExtras();
                        zI = extras != null && extras.containsKey(FusedLocationProviderClient.KEY_VERTICAL_ACCURACY);
                    }
                    if (zI) {
                        sb.append("±");
                        if (i2 >= 26) {
                            F = e1.F(location);
                        } else {
                            Bundle extras2 = location.getExtras();
                            F = extras2 == null ? 0.0f : extras2.getFloat(FusedLocationProviderClient.KEY_VERTICAL_ACCURACY, qf.HUE_RED);
                        }
                        sb.append(decimalFormat2.format(F));
                    }
                    sb.append("m");
                }
                if (location.hasSpeed()) {
                    sb.append(", spd=");
                    sb.append(decimalFormat2.format(location.getSpeed()));
                    if (i2 >= 26) {
                        zH = e1.H(location);
                    } else {
                        Bundle extras3 = location.getExtras();
                        zH = extras3 != null && extras3.containsKey("speedAccuracy");
                    }
                    if (zH) {
                        sb.append("±");
                        if (i2 >= 26) {
                            fC = e1.C(location);
                        } else {
                            Bundle extras4 = location.getExtras();
                            fC = extras4 == null ? 0.0f : extras4.getFloat("speedAccuracy", qf.HUE_RED);
                        }
                        sb.append(decimalFormat2.format(fC));
                    }
                    sb.append("m/s");
                }
                if (location.hasBearing()) {
                    sb.append(", brg=");
                    sb.append(decimalFormat2.format(location.getBearing()));
                    if (i2 >= 26) {
                        zG = e1.G(location);
                    } else {
                        Bundle extras5 = location.getExtras();
                        zG = extras5 != null && extras5.containsKey("bearingAccuracy");
                    }
                    if (zG) {
                        sb.append("±");
                        if (i2 >= 26) {
                            fQ = e1.q(location);
                        } else {
                            Bundle extras6 = location.getExtras();
                            if (extras6 != null) {
                                fQ = extras6.getFloat("bearingAccuracy", qf.HUE_RED);
                            }
                        }
                        sb.append(decimalFormat2.format(fQ));
                    }
                    sb.append("°");
                }
                Bundle extras7 = location.getExtras();
                String string2 = extras7 != null ? extras7.getString("floorLabel") : null;
                if (string2 != null) {
                    sb.append(", fl=");
                    sb.append(string2);
                }
                Bundle extras8 = location.getExtras();
                String string3 = extras8 != null ? extras8.getString("levelId") : null;
                if (string3 != null) {
                    sb.append(", lv=");
                    sb.append(string3);
                }
                long jCurrentTimeMillis = System.currentTimeMillis() - SystemClock.elapsedRealtime();
                sb.append(", ert=");
                long elapsedRealtimeNanos = (location.getElapsedRealtimeNanos() / 1000000) + jCurrentTimeMillis;
                if (elapsedRealtimeNanos >= 0) {
                    string = b93.a.format(new Date(elapsedRealtimeNanos));
                } else {
                    SimpleDateFormat simpleDateFormat = b93.a;
                    string = Long.toString(elapsedRealtimeNanos);
                }
                sb.append(string);
                sb.append('}');
            }
            sb.append(", ");
            z = true;
            i = 100;
        }
        if (z) {
            sb.setLength(sb.length() - 2);
        }
        sb.append("]");
        return sb.toString();
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.v(parcel, 1, getLocations());
        aj2.A(parcel, iZ);
    }
}
