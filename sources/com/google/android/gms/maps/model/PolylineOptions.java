package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.e03;
import defpackage.qf;
import defpackage.ro2;
import defpackage.wh;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PolylineOptions extends AbstractSafeParcelable {
    public static final Parcelable.Creator<PolylineOptions> CREATOR = new ro2((byte) 27);
    public final List a;
    public float b;
    public int c;
    public float d;
    public boolean e;
    public boolean f;
    public boolean g;
    public Cap h;
    public Cap i;
    public int j;
    public List k;
    public final List l;

    public PolylineOptions(List list, float f, int i, float f2, boolean z, boolean z2, boolean z3, Cap cap, Cap cap2, int i2, List list2, List list3) {
        this.b = 10.0f;
        this.c = -16777216;
        this.d = qf.HUE_RED;
        this.e = true;
        this.f = false;
        this.g = false;
        this.h = new wh(0, (byte) 0);
        this.i = new wh(0, (byte) 0);
        this.j = 0;
        this.k = null;
        this.l = new ArrayList();
        this.a = list;
        this.b = f;
        this.c = i;
        this.d = f2;
        this.e = z;
        this.f = z2;
        this.g = z3;
        if (cap != null) {
            this.h = cap;
        }
        if (cap2 != null) {
            this.i = cap2;
        }
        this.j = i2;
        this.k = list2;
        if (list3 != null) {
            this.l = list3;
        }
    }

    public PolylineOptions add(LatLng latLng) {
        List list = this.a;
        e03.h(list, "point must not be null.");
        list.add(latLng);
        return this;
    }

    public PolylineOptions addAll(Iterable<LatLng> iterable) {
        e03.h(iterable, "points must not be null.");
        Iterator<LatLng> it = iterable.iterator();
        while (it.hasNext()) {
            this.a.add(it.next());
        }
        return this;
    }

    public PolylineOptions addAllSpans(Iterable<StyleSpan> iterable) {
        Iterator<StyleSpan> it = iterable.iterator();
        while (it.hasNext()) {
            addSpan(it.next());
        }
        return this;
    }

    public PolylineOptions addSpan(StyleSpan... styleSpanArr) {
        for (StyleSpan styleSpan : styleSpanArr) {
            addSpan(styleSpan);
        }
        return this;
    }

    public PolylineOptions clickable(boolean z) {
        this.g = z;
        return this;
    }

    public PolylineOptions color(int i) {
        this.c = i;
        return this;
    }

    public PolylineOptions endCap(Cap cap) {
        e03.h(cap, "endCap must not be null");
        this.i = cap;
        return this;
    }

    public PolylineOptions geodesic(boolean z) {
        this.f = z;
        return this;
    }

    public int getColor() {
        return this.c;
    }

    public Cap getEndCap() {
        return this.i.a();
    }

    public int getJointType() {
        return this.j;
    }

    public List<PatternItem> getPattern() {
        return this.k;
    }

    public List<LatLng> getPoints() {
        return this.a;
    }

    public Cap getStartCap() {
        return this.h.a();
    }

    public float getWidth() {
        return this.b;
    }

    public float getZIndex() {
        return this.d;
    }

    public boolean isClickable() {
        return this.g;
    }

    public boolean isGeodesic() {
        return this.f;
    }

    public boolean isVisible() {
        return this.e;
    }

    public PolylineOptions jointType(int i) {
        this.j = i;
        return this;
    }

    public PolylineOptions pattern(List<PatternItem> list) {
        this.k = list;
        return this;
    }

    public PolylineOptions startCap(Cap cap) {
        e03.h(cap, "startCap must not be null");
        this.h = cap;
        return this;
    }

    public PolylineOptions visible(boolean z) {
        this.e = z;
        return this;
    }

    public PolylineOptions width(float f) {
        this.b = f;
        return this;
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.v(parcel, 2, getPoints());
        float width = getWidth();
        aj2.x(parcel, 3, 4);
        parcel.writeFloat(width);
        int color = getColor();
        aj2.x(parcel, 4, 4);
        parcel.writeInt(color);
        float zIndex = getZIndex();
        aj2.x(parcel, 5, 4);
        parcel.writeFloat(zIndex);
        boolean zIsVisible = isVisible();
        aj2.x(parcel, 6, 4);
        parcel.writeInt(zIsVisible ? 1 : 0);
        boolean zIsGeodesic = isGeodesic();
        aj2.x(parcel, 7, 4);
        parcel.writeInt(zIsGeodesic ? 1 : 0);
        boolean zIsClickable = isClickable();
        aj2.x(parcel, 8, 4);
        parcel.writeInt(zIsClickable ? 1 : 0);
        aj2.r(parcel, 9, getStartCap(), i);
        aj2.r(parcel, 10, getEndCap(), i);
        int jointType = getJointType();
        aj2.x(parcel, 11, 4);
        parcel.writeInt(jointType);
        aj2.v(parcel, 12, getPattern());
        List<StyleSpan> list = this.l;
        ArrayList arrayList = new ArrayList(list.size());
        for (StyleSpan styleSpan : list) {
            StrokeStyle.Builder builder = new StrokeStyle.Builder(styleSpan.getStyle());
            builder.zzd(this.b);
            builder.zzc(this.e);
            arrayList.add(new StyleSpan(builder.build(), styleSpan.getSegments()));
        }
        aj2.v(parcel, 13, arrayList);
        aj2.A(parcel, iZ);
    }

    public PolylineOptions zIndex(float f) {
        this.d = f;
        return this;
    }

    public PolylineOptions add(LatLng... latLngArr) {
        e03.h(latLngArr, "points must not be null.");
        Collections.addAll(this.a, latLngArr);
        return this;
    }

    public PolylineOptions addSpan(StyleSpan styleSpan) {
        this.l.add(styleSpan);
        return this;
    }

    public PolylineOptions() {
        this.b = 10.0f;
        this.c = -16777216;
        this.d = qf.HUE_RED;
        this.e = true;
        this.f = false;
        this.g = false;
        this.h = new wh(0, (byte) 0);
        this.i = new wh(0, (byte) 0);
        this.j = 0;
        this.k = null;
        this.l = new ArrayList();
        this.a = new ArrayList();
    }
}
