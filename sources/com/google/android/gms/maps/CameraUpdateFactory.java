package com.google.android.gms.maps;

import android.graphics.Point;
import android.os.RemoteException;
import com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate;
import com.google.android.gms.maps.model.CameraPosition;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.LatLngBounds;
import defpackage.e03;
import defpackage.ui2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CameraUpdateFactory {
    public static ICameraUpdateFactoryDelegate a;

    private CameraUpdateFactory() {
    }

    public static ICameraUpdateFactoryDelegate a() {
        ICameraUpdateFactoryDelegate iCameraUpdateFactoryDelegate = a;
        e03.h(iCameraUpdateFactoryDelegate, "CameraUpdateFactory is not initialized");
        return iCameraUpdateFactoryDelegate;
    }

    public static CameraUpdate newCameraPosition(CameraPosition cameraPosition) {
        e03.h(cameraPosition, "cameraPosition must not be null");
        try {
            return new CameraUpdate(a().newCameraPosition(cameraPosition));
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static CameraUpdate newLatLng(LatLng latLng) {
        e03.h(latLng, "latLng must not be null");
        try {
            return new CameraUpdate(a().newLatLng(latLng));
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static CameraUpdate newLatLngBounds(LatLngBounds latLngBounds, int i) {
        e03.h(latLngBounds, "bounds must not be null");
        try {
            return new CameraUpdate(a().newLatLngBounds(latLngBounds, i));
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static CameraUpdate newLatLngZoom(LatLng latLng, float f) {
        e03.h(latLng, "latLng must not be null");
        try {
            return new CameraUpdate(a().newLatLngZoom(latLng, f));
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static CameraUpdate scrollBy(float f, float f2) {
        try {
            return new CameraUpdate(a().scrollBy(f, f2));
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static CameraUpdate zoomBy(float f, Point point) {
        e03.h(point, "focus must not be null");
        try {
            return new CameraUpdate(a().zoomByWithFocus(f, point.x, point.y));
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static CameraUpdate zoomIn() {
        try {
            return new CameraUpdate(a().zoomIn());
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static CameraUpdate zoomOut() {
        try {
            return new CameraUpdate(a().zoomOut());
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static CameraUpdate zoomTo(float f) {
        try {
            return new CameraUpdate(a().zoomTo(f));
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static void zza(ICameraUpdateFactoryDelegate iCameraUpdateFactoryDelegate) {
        e03.g(iCameraUpdateFactoryDelegate);
        a = iCameraUpdateFactoryDelegate;
    }

    public static CameraUpdate newLatLngBounds(LatLngBounds latLngBounds, int i, int i2, int i3) {
        e03.h(latLngBounds, "bounds must not be null");
        try {
            return new CameraUpdate(a().newLatLngBoundsWithSize(latLngBounds, i, i2, i3));
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public static CameraUpdate zoomBy(float f) {
        try {
            return new CameraUpdate(a().zoomBy(f));
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }
}
