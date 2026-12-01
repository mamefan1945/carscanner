package com.google.android.gms.maps;

import android.os.Parcel;
import android.os.RemoteException;
import defpackage.b03;
import defpackage.qz2;
import defpackage.ui2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class UiSettings {
    public final b03 a;

    public UiSettings(b03 b03Var) {
        this.a = b03Var;
    }

    public boolean isCompassEnabled() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 10);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isIndoorLevelPickerEnabled() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 17);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isMapToolbarEnabled() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 19);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isMyLocationButtonEnabled() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 11);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isRotateGesturesEnabled() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 15);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isScrollGesturesEnabled() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 12);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isScrollGesturesEnabledDuringRotateOrZoom() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 12);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isTiltGesturesEnabled() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 14);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isZoomControlsEnabled() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 9);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isZoomGesturesEnabled() {
        try {
            b03 b03Var = this.a;
            Parcel parcelH1 = b03Var.h1(b03Var.i1(), 13);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public void setAllGesturesEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 8);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setCompassEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 2);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setIndoorLevelPickerEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 16);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setMapToolbarEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 18);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setMyLocationButtonEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 3);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setRotateGesturesEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 7);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setScrollGesturesEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 4);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setScrollGesturesEnabledDuringRotateOrZoom(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 20);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setTiltGesturesEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 6);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setZoomControlsEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 1);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setZoomGesturesEnabled(boolean z) {
        try {
            b03 b03Var = this.a;
            Parcel parcelI1 = b03Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            b03Var.l1(parcelI1, 5);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}
