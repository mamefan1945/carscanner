package defpackage;

import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;
import com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate;
import com.google.android.gms.maps.model.CameraPosition;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.LatLngBounds;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qr2 extends bj2 implements ICameraUpdateFactoryDelegate {
    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper newCameraPosition(CameraPosition cameraPosition) {
        Parcel parcelI1 = i1();
        qz2.c(parcelI1, cameraPosition);
        return kr2.c(h1(parcelI1, 7));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper newLatLng(LatLng latLng) {
        Parcel parcelI1 = i1();
        qz2.c(parcelI1, latLng);
        return kr2.c(h1(parcelI1, 8));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper newLatLngBounds(LatLngBounds latLngBounds, int i) {
        Parcel parcelI1 = i1();
        qz2.c(parcelI1, latLngBounds);
        parcelI1.writeInt(i);
        return kr2.c(h1(parcelI1, 10));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper newLatLngBoundsWithSize(LatLngBounds latLngBounds, int i, int i2, int i3) {
        Parcel parcelI1 = i1();
        qz2.c(parcelI1, latLngBounds);
        parcelI1.writeInt(i);
        parcelI1.writeInt(i2);
        parcelI1.writeInt(i3);
        return kr2.c(h1(parcelI1, 11));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper newLatLngZoom(LatLng latLng, float f) {
        Parcel parcelI1 = i1();
        qz2.c(parcelI1, latLng);
        parcelI1.writeFloat(f);
        return kr2.c(h1(parcelI1, 9));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper scrollBy(float f, float f2) {
        Parcel parcelI1 = i1();
        parcelI1.writeFloat(f);
        parcelI1.writeFloat(f2);
        return kr2.c(h1(parcelI1, 3));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper zoomBy(float f) {
        Parcel parcelI1 = i1();
        parcelI1.writeFloat(f);
        return kr2.c(h1(parcelI1, 5));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper zoomByWithFocus(float f, int i, int i2) {
        Parcel parcelI1 = i1();
        parcelI1.writeFloat(f);
        parcelI1.writeInt(i);
        parcelI1.writeInt(i2);
        return kr2.c(h1(parcelI1, 6));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper zoomIn() {
        return kr2.c(h1(i1(), 1));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper zoomOut() {
        return kr2.c(h1(i1(), 2));
    }

    @Override // com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate
    public final IObjectWrapper zoomTo(float f) {
        Parcel parcelI1 = i1();
        parcelI1.writeFloat(f);
        return kr2.c(h1(parcelI1, 4));
    }
}
