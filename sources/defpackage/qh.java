package defpackage;

import android.accounts.Account;
import android.app.PendingIntent;
import android.content.Intent;
import android.content.IntentSender;
import android.location.Location;
import android.net.Uri;
import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import android.os.WorkSource;
import android.support.v4.media.MediaMetadataCompat;
import android.support.v4.media.RatingCompat;
import android.support.v4.media.session.PlaybackStateCompat;
import androidx.car.app.serialization.Bundleable;
import androidx.fragment.app.b;
import androidx.versionedparcelable.ParcelImpl;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.Scope;
import com.google.android.gms.location.LastLocationRequest;
import com.google.android.gms.location.LocationRequest;
import com.google.android.gms.location.LocationResult;
import com.google.android.gms.location.LocationSettingsRequest;
import com.google.android.gms.location.LocationSettingsStates;
import com.google.android.gms.maps.GoogleMapOptions;
import com.google.android.gms.maps.model.CameraPosition;
import com.google.android.gms.maps.model.LatLngBounds;
import com.google.android.material.datepicker.DateValidatorPointForward;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qh implements Parcelable.Creator {
    public final /* synthetic */ byte a;

    public /* synthetic */ qh(byte b) {
        this.a = b;
    }

    @Override // android.os.Parcelable.Creator
    public final Object createFromParcel(Parcel parcel) {
        ArrayList arrayListJ = null;
        ArrayList arrayListJ2 = null;
        m73 m73Var = null;
        Account account = null;
        ConnectionResult connectionResult = null;
        ArrayList arrayListH = null;
        int iV = 0;
        boolean zP = false;
        boolean zP2 = false;
        int iV2 = 0;
        int iV3 = 0;
        switch (this.a) {
            case 0:
                Bundle bundle = parcel.readBundle(qh.class.getClassLoader());
                Objects.requireNonNull(bundle);
                return new Bundleable(bundle);
            case 1:
                x1 x1Var = new x1();
                x1Var.openSubMenuId = parcel.readInt();
                return x1Var;
            case 2:
                t9 t9Var = new t9(parcel);
                t9Var.a = parcel.readByte() != 0;
                return t9Var;
            case 3:
                return new xd(parcel);
            case 4:
                df dfVar = new df(parcel);
                dfVar.a = parcel.readFloat();
                dfVar.b = parcel.readFloat();
                ArrayList arrayList = new ArrayList();
                dfVar.c = arrayList;
                parcel.readList(arrayList, Float.class.getClassLoader());
                dfVar.d = parcel.readFloat();
                dfVar.e = parcel.createBooleanArray()[0];
                return dfVar;
            case 5:
                return new DateValidatorPointForward(parcel.readLong());
            case 6:
                dd0 dd0Var = new dd0();
                dd0Var.e = null;
                dd0Var.f = new ArrayList();
                dd0Var.g = new ArrayList();
                dd0Var.a = parcel.createStringArrayList();
                dd0Var.b = parcel.createStringArrayList();
                dd0Var.c = (b[]) parcel.createTypedArray(b.CREATOR);
                dd0Var.d = parcel.readInt();
                dd0Var.e = parcel.readString();
                dd0Var.f = parcel.createStringArrayList();
                dd0Var.g = parcel.createTypedArrayList(xd.CREATOR);
                dd0Var.h = parcel.createTypedArrayList(yc0.CREATOR);
                return dd0Var;
            case 7:
                parcel.getClass();
                Parcelable parcelable = parcel.readParcelable(IntentSender.class.getClassLoader());
                parcelable.getClass();
                return new gm0((IntentSender) parcelable, (Intent) parcel.readParcelable(Intent.class.getClassLoader()), parcel.readInt(), parcel.readInt());
            case 8:
                fx0 fx0Var = new fx0(parcel);
                fx0Var.a = ((Integer) parcel.readValue(fx0.class.getClassLoader())).intValue();
                return fx0Var;
            case 9:
                return new MediaMetadataCompat(parcel);
            case 10:
                t41 t41Var = new t41();
                t41Var.a = parcel.readInt();
                t41Var.b = (da1) parcel.readParcelable(t41.class.getClassLoader());
                return t41Var;
            case 11:
                return new ParcelImpl(parcel);
            case 12:
                return new PlaybackStateCompat(parcel);
            case 13:
                return new RatingCompat(parcel.readInt(), parcel.readFloat());
            case 14:
                sv1 sv1Var = new sv1();
                sv1Var.b = (Long) parcel.readValue(Long.class.getClassLoader());
                return sv1Var;
            case 15:
                px1 px1Var = new px1();
                px1Var.a = parcel.readInt();
                px1Var.b = parcel.readInt();
                int i = parcel.readInt();
                px1Var.c = i;
                if (i > 0) {
                    int[] iArr = new int[i];
                    px1Var.d = iArr;
                    parcel.readIntArray(iArr);
                }
                int i2 = parcel.readInt();
                px1Var.e = i2;
                if (i2 > 0) {
                    int[] iArr2 = new int[i2];
                    px1Var.f = iArr2;
                    parcel.readIntArray(iArr2);
                }
                px1Var.h = parcel.readInt() == 1;
                px1Var.i = parcel.readInt() == 1;
                px1Var.j = parcel.readInt() == 1;
                px1Var.g = parcel.readArrayList(ox1.class.getClassLoader());
                return px1Var;
            case 16:
                return new j22(parcel.readInt(), parcel.readInt(), parcel.readInt(), parcel.readInt());
            case 17:
                int iC = ah2.C(parcel);
                while (parcel.dataPosition() < iC) {
                    int i3 = parcel.readInt();
                    char c = (char) i3;
                    if (c == 1) {
                        iV = ah2.v(parcel, i3);
                    } else if (c != 2) {
                        ah2.z(parcel, i3);
                    } else {
                        arrayListJ = ah2.j(parcel, i3, q01.CREATOR);
                    }
                }
                ah2.m(parcel, iC);
                return new g12(iV, arrayListJ);
            case 18:
                int iC2 = ah2.C(parcel);
                long jX = 0;
                String strG = null;
                String strG2 = null;
                String strG3 = null;
                String strG4 = null;
                Uri uri = null;
                String strG5 = null;
                String strG6 = null;
                ArrayList arrayListJ3 = null;
                String strG7 = null;
                String strG8 = null;
                while (parcel.dataPosition() < iC2) {
                    int i4 = parcel.readInt();
                    switch ((char) i4) {
                        case 2:
                            strG = ah2.g(parcel, i4);
                            break;
                        case 3:
                            strG2 = ah2.g(parcel, i4);
                            break;
                        case 4:
                            strG3 = ah2.g(parcel, i4);
                            break;
                        case 5:
                            strG4 = ah2.g(parcel, i4);
                            break;
                        case 6:
                            uri = (Uri) ah2.f(parcel, i4, Uri.CREATOR);
                            break;
                        case 7:
                            strG5 = ah2.g(parcel, i4);
                            break;
                        case '\b':
                            jX = ah2.x(parcel, i4);
                            break;
                        case '\t':
                            strG6 = ah2.g(parcel, i4);
                            break;
                        case '\n':
                            arrayListJ3 = ah2.j(parcel, i4, Scope.CREATOR);
                            break;
                        case 11:
                            strG7 = ah2.g(parcel, i4);
                            break;
                        case '\f':
                            strG8 = ah2.g(parcel, i4);
                            break;
                        default:
                            ah2.z(parcel, i4);
                            break;
                    }
                }
                ah2.m(parcel, iC2);
                return new GoogleSignInAccount(strG, strG2, strG3, strG4, uri, strG5, jX, strG6, arrayListJ3, strG7, strG8);
            case 19:
                int iC3 = ah2.C(parcel);
                String strG9 = null;
                while (parcel.dataPosition() < iC3) {
                    int i5 = parcel.readInt();
                    char c2 = (char) i5;
                    if (c2 == 1) {
                        arrayListH = ah2.h(parcel, i5);
                    } else if (c2 != 2) {
                        ah2.z(parcel, i5);
                    } else {
                        strG9 = ah2.g(parcel, i5);
                    }
                }
                ah2.m(parcel, iC3);
                return new mk2(strG9, arrayListH);
            case 20:
                int iC4 = ah2.C(parcel);
                fl2 fl2Var = null;
                while (parcel.dataPosition() < iC4) {
                    int i6 = parcel.readInt();
                    char c3 = (char) i6;
                    if (c3 == 1) {
                        iV3 = ah2.v(parcel, i6);
                    } else if (c3 == 2) {
                        connectionResult = (ConnectionResult) ah2.f(parcel, i6, ConnectionResult.CREATOR);
                    } else if (c3 != 3) {
                        ah2.z(parcel, i6);
                    } else {
                        fl2Var = (fl2) ah2.f(parcel, i6, fl2.CREATOR);
                    }
                }
                ah2.m(parcel, iC4);
                return new vk2(iV3, connectionResult, fl2Var);
            case 21:
                int iC5 = ah2.C(parcel);
                GoogleSignInAccount googleSignInAccount = null;
                int iV4 = 0;
                while (parcel.dataPosition() < iC5) {
                    int i7 = parcel.readInt();
                    char c4 = (char) i7;
                    if (c4 == 1) {
                        iV2 = ah2.v(parcel, i7);
                    } else if (c4 == 2) {
                        account = (Account) ah2.f(parcel, i7, Account.CREATOR);
                    } else if (c4 == 3) {
                        iV4 = ah2.v(parcel, i7);
                    } else if (c4 != 4) {
                        ah2.z(parcel, i7);
                    } else {
                        googleSignInAccount = (GoogleSignInAccount) ah2.f(parcel, i7, GoogleSignInAccount.CREATOR);
                    }
                }
                ah2.m(parcel, iC5);
                return new el2(iV2, account, iV4, googleSignInAccount);
            case 22:
                int iC6 = ah2.C(parcel);
                PendingIntent pendingIntent = null;
                String strG10 = null;
                Integer numW = null;
                int iV5 = 0;
                int iV6 = 0;
                while (parcel.dataPosition() < iC6) {
                    int i8 = parcel.readInt();
                    char c5 = (char) i8;
                    if (c5 == 1) {
                        iV5 = ah2.v(parcel, i8);
                    } else if (c5 == 2) {
                        iV6 = ah2.v(parcel, i8);
                    } else if (c5 == 3) {
                        pendingIntent = (PendingIntent) ah2.f(parcel, i8, PendingIntent.CREATOR);
                    } else if (c5 == 4) {
                        strG10 = ah2.g(parcel, i8);
                    } else if (c5 != 5) {
                        ah2.z(parcel, i8);
                    } else {
                        numW = ah2.w(parcel, i8);
                    }
                }
                ah2.m(parcel, iC6);
                return new ConnectionResult(iV5, iV6, pendingIntent, strG10, numW);
            case 23:
                int iC7 = ah2.C(parcel);
                long jX2 = Long.MAX_VALUE;
                m73 m73Var2 = null;
                int iV7 = 0;
                boolean zP3 = false;
                while (parcel.dataPosition() < iC7) {
                    int i9 = parcel.readInt();
                    char c6 = (char) i9;
                    if (c6 == 1) {
                        jX2 = ah2.x(parcel, i9);
                    } else if (c6 == 2) {
                        iV7 = ah2.v(parcel, i9);
                    } else if (c6 == 3) {
                        zP3 = ah2.p(parcel, i9);
                    } else if (c6 != 5) {
                        ah2.z(parcel, i9);
                    } else {
                        m73Var2 = (m73) ah2.f(parcel, i9, m73.CREATOR);
                    }
                }
                ah2.m(parcel, iC7);
                return new LastLocationRequest(jX2, iV7, zP3, m73Var2);
            case 24:
                int iC8 = ah2.C(parcel);
                byte bQ = -1;
                byte bQ2 = -1;
                byte bQ3 = -1;
                byte bQ4 = -1;
                byte bQ5 = -1;
                byte bQ6 = -1;
                byte bQ7 = -1;
                byte bQ8 = -1;
                byte bQ9 = -1;
                byte bQ10 = -1;
                byte bQ11 = -1;
                byte bQ12 = -1;
                CameraPosition cameraPosition = null;
                Float fT = null;
                Float fT2 = null;
                LatLngBounds latLngBounds = null;
                Integer numW2 = null;
                String strG11 = null;
                int iV8 = 0;
                int iV9 = 0;
                while (parcel.dataPosition() < iC8) {
                    int i10 = parcel.readInt();
                    switch ((char) i10) {
                        case 2:
                            bQ = ah2.q(parcel, i10);
                            break;
                        case 3:
                            bQ2 = ah2.q(parcel, i10);
                            break;
                        case 4:
                            iV8 = ah2.v(parcel, i10);
                            break;
                        case 5:
                            cameraPosition = (CameraPosition) ah2.f(parcel, i10, CameraPosition.CREATOR);
                            break;
                        case 6:
                            bQ3 = ah2.q(parcel, i10);
                            break;
                        case 7:
                            bQ4 = ah2.q(parcel, i10);
                            break;
                        case '\b':
                            bQ5 = ah2.q(parcel, i10);
                            break;
                        case '\t':
                            bQ6 = ah2.q(parcel, i10);
                            break;
                        case '\n':
                            bQ7 = ah2.q(parcel, i10);
                            break;
                        case 11:
                            bQ8 = ah2.q(parcel, i10);
                            break;
                        case '\f':
                            bQ9 = ah2.q(parcel, i10);
                            break;
                        case '\r':
                        case 22:
                        default:
                            ah2.z(parcel, i10);
                            break;
                        case 14:
                            bQ10 = ah2.q(parcel, i10);
                            break;
                        case 15:
                            bQ11 = ah2.q(parcel, i10);
                            break;
                        case 16:
                            fT = ah2.t(parcel, i10);
                            break;
                        case 17:
                            fT2 = ah2.t(parcel, i10);
                            break;
                        case 18:
                            latLngBounds = (LatLngBounds) ah2.f(parcel, i10, LatLngBounds.CREATOR);
                            break;
                        case 19:
                            bQ12 = ah2.q(parcel, i10);
                            break;
                        case 20:
                            numW2 = ah2.w(parcel, i10);
                            break;
                        case 21:
                            strG11 = ah2.g(parcel, i10);
                            break;
                        case 23:
                            iV9 = ah2.v(parcel, i10);
                            break;
                    }
                }
                ah2.m(parcel, iC8);
                return new GoogleMapOptions(bQ, bQ2, iV8, cameraPosition, bQ3, bQ4, bQ5, bQ6, bQ7, bQ8, bQ9, bQ10, bQ11, fT, fT2, latLngBounds, bQ12, numW2, strG11, iV9);
            case 25:
                int iC9 = ah2.C(parcel);
                while (parcel.dataPosition() < iC9) {
                    int i11 = parcel.readInt();
                    char c7 = (char) i11;
                    if (c7 == 1) {
                        zP2 = ah2.p(parcel, i11);
                    } else if (c7 != 2) {
                        ah2.z(parcel, i11);
                    } else {
                        m73Var = (m73) ah2.f(parcel, i11, m73.CREATOR);
                    }
                }
                ah2.m(parcel, iC9);
                return new mm2(zP2, m73Var);
            case 26:
                int iC10 = ah2.C(parcel);
                WorkSource workSource = new WorkSource();
                float fS = 0.0f;
                long jX3 = 0;
                long jX4 = Long.MAX_VALUE;
                long jX5 = Long.MAX_VALUE;
                long jX6 = -1;
                int iV10 = Integer.MAX_VALUE;
                m73 m73Var3 = null;
                boolean zP4 = false;
                int iV11 = 0;
                int iV12 = 0;
                boolean zP5 = false;
                long jX7 = 600000;
                long jX8 = 3600000;
                int iV13 = 102;
                while (parcel.dataPosition() < iC10) {
                    int i12 = parcel.readInt();
                    switch ((char) i12) {
                        case 1:
                            iV13 = ah2.v(parcel, i12);
                            break;
                        case 2:
                            jX8 = ah2.x(parcel, i12);
                            break;
                        case 3:
                            jX7 = ah2.x(parcel, i12);
                            break;
                        case 4:
                        case 14:
                        default:
                            ah2.z(parcel, i12);
                            break;
                        case 5:
                            jX4 = ah2.x(parcel, i12);
                            break;
                        case 6:
                            iV10 = ah2.v(parcel, i12);
                            break;
                        case 7:
                            fS = ah2.s(parcel, i12);
                            break;
                        case '\b':
                            jX3 = ah2.x(parcel, i12);
                            break;
                        case '\t':
                            zP4 = ah2.p(parcel, i12);
                            break;
                        case '\n':
                            jX5 = ah2.x(parcel, i12);
                            break;
                        case 11:
                            jX6 = ah2.x(parcel, i12);
                            break;
                        case '\f':
                            iV11 = ah2.v(parcel, i12);
                            break;
                        case '\r':
                            iV12 = ah2.v(parcel, i12);
                            break;
                        case 15:
                            zP5 = ah2.p(parcel, i12);
                            break;
                        case 16:
                            workSource = (WorkSource) ah2.f(parcel, i12, WorkSource.CREATOR);
                            break;
                        case 17:
                            m73Var3 = (m73) ah2.f(parcel, i12, m73.CREATOR);
                            break;
                    }
                }
                ah2.m(parcel, iC10);
                return new LocationRequest(iV13, jX8, jX7, jX3, jX4, jX5, iV10, fS, zP4, jX6, iV11, iV12, zP5, workSource, m73Var3);
            case 27:
                int iC11 = ah2.C(parcel);
                List listJ = LocationResult.b;
                while (parcel.dataPosition() < iC11) {
                    int i13 = parcel.readInt();
                    if (((char) i13) != 1) {
                        ah2.z(parcel, i13);
                    } else {
                        listJ = ah2.j(parcel, i13, Location.CREATOR);
                    }
                }
                ah2.m(parcel, iC11);
                return new LocationResult(listJ);
            case 28:
                int iC12 = ah2.C(parcel);
                boolean zP6 = false;
                while (parcel.dataPosition() < iC12) {
                    int i14 = parcel.readInt();
                    char c8 = (char) i14;
                    if (c8 == 1) {
                        arrayListJ2 = ah2.j(parcel, i14, LocationRequest.CREATOR);
                    } else if (c8 == 2) {
                        zP = ah2.p(parcel, i14);
                    } else if (c8 != 3) {
                        ah2.z(parcel, i14);
                    } else {
                        zP6 = ah2.p(parcel, i14);
                    }
                }
                ah2.m(parcel, iC12);
                return new LocationSettingsRequest(arrayListJ2, zP, zP6);
            default:
                int iC13 = ah2.C(parcel);
                boolean zP7 = false;
                boolean zP8 = false;
                boolean zP9 = false;
                boolean zP10 = false;
                boolean zP11 = false;
                boolean zP12 = false;
                while (parcel.dataPosition() < iC13) {
                    int i15 = parcel.readInt();
                    switch ((char) i15) {
                        case 1:
                            zP7 = ah2.p(parcel, i15);
                            break;
                        case 2:
                            zP8 = ah2.p(parcel, i15);
                            break;
                        case 3:
                            zP9 = ah2.p(parcel, i15);
                            break;
                        case 4:
                            zP10 = ah2.p(parcel, i15);
                            break;
                        case 5:
                            zP11 = ah2.p(parcel, i15);
                            break;
                        case 6:
                            zP12 = ah2.p(parcel, i15);
                            break;
                        default:
                            ah2.z(parcel, i15);
                            break;
                    }
                }
                ah2.m(parcel, iC13);
                return new LocationSettingsStates(zP7, zP8, zP9, zP10, zP11, zP12);
        }
    }

    @Override // android.os.Parcelable.Creator
    public final Object[] newArray(int i) {
        switch (this.a) {
            case 0:
                return new Bundleable[i];
            case 1:
                return new x1[i];
            case 2:
                return new t9[i];
            case 3:
                return new xd[i];
            case 4:
                return new df[i];
            case 5:
                return new DateValidatorPointForward[i];
            case 6:
                return new dd0[i];
            case 7:
                return new gm0[i];
            case 8:
                return new fx0[i];
            case 9:
                return new MediaMetadataCompat[i];
            case 10:
                return new t41[i];
            case 11:
                return new ParcelImpl[i];
            case 12:
                return new PlaybackStateCompat[i];
            case 13:
                return new RatingCompat[i];
            case 14:
                return new sv1[i];
            case 15:
                return new px1[i];
            case 16:
                return new j22[i];
            case 17:
                return new g12[i];
            case 18:
                return new GoogleSignInAccount[i];
            case 19:
                return new mk2[i];
            case 20:
                return new vk2[i];
            case 21:
                return new el2[i];
            case 22:
                return new ConnectionResult[i];
            case 23:
                return new LastLocationRequest[i];
            case 24:
                return new GoogleMapOptions[i];
            case 25:
                return new mm2[i];
            case 26:
                return new LocationRequest[i];
            case 27:
                return new LocationResult[i];
            case 28:
                return new LocationSettingsRequest[i];
            default:
                return new LocationSettingsStates[i];
        }
    }
}
