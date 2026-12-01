package defpackage;

import android.os.Binder;
import android.os.Bundle;
import android.os.Handler;
import android.os.IBinder;
import android.os.Looper;
import android.os.Parcel;
import android.os.Parcelable;
import android.support.customtabs.IAuthTabCallback;
import androidx.browser.auth.AuthTabCallback;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mu extends Binder implements IAuthTabCallback {
    public final Executor a;
    public final /* synthetic */ Executor b;
    public final /* synthetic */ AuthTabCallback c;

    public mu(AuthTabCallback authTabCallback, Executor executor) {
        this.b = executor;
        this.c = authTabCallback;
        attachInterface(this, IAuthTabCallback.DESCRIPTOR);
        this.a = executor == null ? new lq(new Handler(Looper.getMainLooper()), (byte) 1) : executor;
    }

    @Override // android.support.customtabs.IAuthTabCallback
    public final void onExtraCallback(String str, Bundle bundle) {
        AuthTabCallback authTabCallback = this.c;
        if (authTabCallback == null) {
            return;
        }
        long jClearCallingIdentity = Binder.clearCallingIdentity();
        try {
            this.a.execute(new lu(authTabCallback, str, bundle, (byte) 0));
        } finally {
            Binder.restoreCallingIdentity(jClearCallingIdentity);
        }
    }

    @Override // android.support.customtabs.IAuthTabCallback
    public final Bundle onExtraCallbackWithResult(String str, Bundle bundle) {
        AuthTabCallback authTabCallback = this.c;
        if (authTabCallback == null) {
            return Bundle.EMPTY;
        }
        long jClearCallingIdentity = Binder.clearCallingIdentity();
        try {
            return authTabCallback.onExtraCallbackWithResult(str, bundle);
        } finally {
            Binder.restoreCallingIdentity(jClearCallingIdentity);
        }
    }

    @Override // android.support.customtabs.IAuthTabCallback
    public final void onNavigationEvent(int i, Bundle bundle) {
        AuthTabCallback authTabCallback = this.c;
        if (authTabCallback == null) {
            return;
        }
        long jClearCallingIdentity = Binder.clearCallingIdentity();
        try {
            this.a.execute(new gq(authTabCallback, i, bundle, (byte) 2));
        } finally {
            Binder.restoreCallingIdentity(jClearCallingIdentity);
        }
    }

    @Override // android.os.Binder
    public final boolean onTransact(int i, Parcel parcel, Parcel parcel2, int i2) {
        String str = IAuthTabCallback.DESCRIPTOR;
        if (i >= 1 && i <= 16777215) {
            parcel.enforceInterface(str);
        }
        if (i == 1598968902) {
            parcel2.writeString(str);
            return true;
        }
        if (i == 2) {
            int i3 = parcel.readInt();
            Parcelable.Creator creator = Bundle.CREATOR;
            onNavigationEvent(i3, (Bundle) uy1.h(parcel));
            return true;
        }
        if (i == 3) {
            String string = parcel.readString();
            Parcelable.Creator creator2 = Bundle.CREATOR;
            onExtraCallback(string, (Bundle) uy1.h(parcel));
            return true;
        }
        if (i != 4) {
            if (i != 5) {
                return super.onTransact(i, parcel, parcel2, i2);
            }
            Parcelable.Creator creator3 = Bundle.CREATOR;
            onWarmupCompleted((Bundle) uy1.h(parcel));
            return true;
        }
        String string2 = parcel.readString();
        Parcelable.Creator creator4 = Bundle.CREATOR;
        Bundle bundleOnExtraCallbackWithResult = onExtraCallbackWithResult(string2, (Bundle) uy1.h(parcel));
        parcel2.writeNoException();
        if (bundleOnExtraCallbackWithResult != null) {
            parcel2.writeInt(1);
            bundleOnExtraCallbackWithResult.writeToParcel(parcel2, 1);
        } else {
            parcel2.writeInt(0);
        }
        return true;
    }

    @Override // android.support.customtabs.IAuthTabCallback
    public final void onWarmupCompleted(Bundle bundle) {
        AuthTabCallback authTabCallback = this.c;
        if (authTabCallback == null) {
            return;
        }
        long jClearCallingIdentity = Binder.clearCallingIdentity();
        try {
            this.a.execute(new e8((Object) authTabCallback, (Object) bundle, (byte) 6));
        } finally {
            Binder.restoreCallingIdentity(jClearCallingIdentity);
        }
    }

    @Override // android.os.IInterface
    public final IBinder asBinder() {
        return this;
    }
}
