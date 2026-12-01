package androidx.car.app;

import android.os.IInterface;
import android.util.Log;
import androidx.car.app.CarContext;
import androidx.car.app.HostDispatcher;
import androidx.car.app.IAppHost;
import androidx.car.app.ICarHost;
import androidx.car.app.constraints.IConstraintHost;
import androidx.car.app.media.IMediaPlaybackHost;
import androidx.car.app.navigation.INavigationHost;
import androidx.car.app.suggestion.ISuggestionHost;
import defpackage.h22;
import defpackage.ni0;
import defpackage.pi0;
import defpackage.sk1;
import java.security.InvalidParameterException;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class HostDispatcher {
    public ICarHost a;
    public IAppHost b;
    public IConstraintHost c;
    public INavigationHost d;
    public ISuggestionHost e;
    public IMediaPlaybackHost f;

    /* JADX WARN: Failed to restore switch over string. Please report as a decompilation issue */
    public final IInterface a(String str) {
        if (this.a == null) {
            Log.e("CarApp.Dispatch", "Host is not bound when attempting to retrieve host service");
            return null;
        }
        try {
            switch (str.hashCode()) {
                case -1606703562:
                    if (str.equals(CarContext.CONSTRAINT_SERVICE)) {
                        IConstraintHost iConstraintHost = this.c;
                        if (iConstraintHost != null) {
                            return iConstraintHost;
                        }
                        final byte b = 1;
                        IConstraintHost iConstraintHost2 = (IConstraintHost) androidx.car.app.utils.f.e("getHost(Constraints)", new sk1(this) { // from class: oi0
                            public final /* synthetic */ HostDispatcher b;

                            {
                                this.b = this;
                            }

                            @Override // defpackage.sk1
                            public final Object call() {
                                byte b2 = b;
                                HostDispatcher hostDispatcher = this.b;
                                switch (b2) {
                                    case 0:
                                        ICarHost iCarHost = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost);
                                        return IAppHost.Stub.asInterface(iCarHost.getHost("app"));
                                    case 1:
                                        ICarHost iCarHost2 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost2);
                                        return IConstraintHost.Stub.asInterface(iCarHost2.getHost(CarContext.CONSTRAINT_SERVICE));
                                    case 2:
                                        ICarHost iCarHost3 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost3);
                                        return ISuggestionHost.Stub.asInterface(iCarHost3.getHost(CarContext.SUGGESTION_SERVICE));
                                    case 3:
                                        ICarHost iCarHost4 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost4);
                                        return IMediaPlaybackHost.Stub.asInterface(iCarHost4.getHost(CarContext.MEDIA_PLAYBACK_SERVICE));
                                    default:
                                        ICarHost iCarHost5 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost5);
                                        return INavigationHost.Stub.asInterface(iCarHost5.getHost("navigation"));
                                }
                            }
                        });
                        this.c = iConstraintHost2;
                        return iConstraintHost2;
                    }
                    break;
                case 96801:
                    if (str.equals("app")) {
                        IAppHost iAppHost = this.b;
                        if (iAppHost != null) {
                            return iAppHost;
                        }
                        final byte b2 = 0;
                        IAppHost iAppHost2 = (IAppHost) androidx.car.app.utils.f.e("getHost(App)", new sk1(this) { // from class: oi0
                            public final /* synthetic */ HostDispatcher b;

                            {
                                this.b = this;
                            }

                            @Override // defpackage.sk1
                            public final Object call() {
                                byte b3 = b2;
                                HostDispatcher hostDispatcher = this.b;
                                switch (b3) {
                                    case 0:
                                        ICarHost iCarHost = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost);
                                        return IAppHost.Stub.asInterface(iCarHost.getHost("app"));
                                    case 1:
                                        ICarHost iCarHost2 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost2);
                                        return IConstraintHost.Stub.asInterface(iCarHost2.getHost(CarContext.CONSTRAINT_SERVICE));
                                    case 2:
                                        ICarHost iCarHost3 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost3);
                                        return ISuggestionHost.Stub.asInterface(iCarHost3.getHost(CarContext.SUGGESTION_SERVICE));
                                    case 3:
                                        ICarHost iCarHost4 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost4);
                                        return IMediaPlaybackHost.Stub.asInterface(iCarHost4.getHost(CarContext.MEDIA_PLAYBACK_SERVICE));
                                    default:
                                        ICarHost iCarHost5 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost5);
                                        return INavigationHost.Stub.asInterface(iCarHost5.getHost("navigation"));
                                }
                            }
                        });
                        this.b = iAppHost2;
                        return iAppHost2;
                    }
                    break;
                case 98260:
                    if (str.equals(CarContext.CAR_SERVICE)) {
                        return this.a;
                    }
                    break;
                case 1197722116:
                    if (str.equals(CarContext.SUGGESTION_SERVICE)) {
                        ISuggestionHost iSuggestionHost = this.e;
                        if (iSuggestionHost != null) {
                            return iSuggestionHost;
                        }
                        final byte b3 = 2;
                        ISuggestionHost iSuggestionHost2 = (ISuggestionHost) androidx.car.app.utils.f.e("getHost(Suggestion)", new sk1(this) { // from class: oi0
                            public final /* synthetic */ HostDispatcher b;

                            {
                                this.b = this;
                            }

                            @Override // defpackage.sk1
                            public final Object call() {
                                byte b4 = b3;
                                HostDispatcher hostDispatcher = this.b;
                                switch (b4) {
                                    case 0:
                                        ICarHost iCarHost = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost);
                                        return IAppHost.Stub.asInterface(iCarHost.getHost("app"));
                                    case 1:
                                        ICarHost iCarHost2 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost2);
                                        return IConstraintHost.Stub.asInterface(iCarHost2.getHost(CarContext.CONSTRAINT_SERVICE));
                                    case 2:
                                        ICarHost iCarHost3 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost3);
                                        return ISuggestionHost.Stub.asInterface(iCarHost3.getHost(CarContext.SUGGESTION_SERVICE));
                                    case 3:
                                        ICarHost iCarHost4 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost4);
                                        return IMediaPlaybackHost.Stub.asInterface(iCarHost4.getHost(CarContext.MEDIA_PLAYBACK_SERVICE));
                                    default:
                                        ICarHost iCarHost5 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost5);
                                        return INavigationHost.Stub.asInterface(iCarHost5.getHost("navigation"));
                                }
                            }
                        });
                        this.e = iSuggestionHost2;
                        return iSuggestionHost2;
                    }
                    break;
                case 1569536022:
                    if (str.equals(CarContext.MEDIA_PLAYBACK_SERVICE)) {
                        IMediaPlaybackHost iMediaPlaybackHost = this.f;
                        if (iMediaPlaybackHost != null) {
                            return iMediaPlaybackHost;
                        }
                        final byte b4 = 3;
                        IMediaPlaybackHost iMediaPlaybackHost2 = (IMediaPlaybackHost) androidx.car.app.utils.f.e("getHost(Media)", new sk1(this) { // from class: oi0
                            public final /* synthetic */ HostDispatcher b;

                            {
                                this.b = this;
                            }

                            @Override // defpackage.sk1
                            public final Object call() {
                                byte b5 = b4;
                                HostDispatcher hostDispatcher = this.b;
                                switch (b5) {
                                    case 0:
                                        ICarHost iCarHost = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost);
                                        return IAppHost.Stub.asInterface(iCarHost.getHost("app"));
                                    case 1:
                                        ICarHost iCarHost2 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost2);
                                        return IConstraintHost.Stub.asInterface(iCarHost2.getHost(CarContext.CONSTRAINT_SERVICE));
                                    case 2:
                                        ICarHost iCarHost3 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost3);
                                        return ISuggestionHost.Stub.asInterface(iCarHost3.getHost(CarContext.SUGGESTION_SERVICE));
                                    case 3:
                                        ICarHost iCarHost4 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost4);
                                        return IMediaPlaybackHost.Stub.asInterface(iCarHost4.getHost(CarContext.MEDIA_PLAYBACK_SERVICE));
                                    default:
                                        ICarHost iCarHost5 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost5);
                                        return INavigationHost.Stub.asInterface(iCarHost5.getHost("navigation"));
                                }
                            }
                        });
                        this.f = iMediaPlaybackHost2;
                        return iMediaPlaybackHost2;
                    }
                    break;
                case 1862666772:
                    if (str.equals("navigation")) {
                        INavigationHost iNavigationHost = this.d;
                        if (iNavigationHost != null) {
                            return iNavigationHost;
                        }
                        final byte b5 = 4;
                        INavigationHost iNavigationHost2 = (INavigationHost) androidx.car.app.utils.f.e("getHost(Navigation)", new sk1(this) { // from class: oi0
                            public final /* synthetic */ HostDispatcher b;

                            {
                                this.b = this;
                            }

                            @Override // defpackage.sk1
                            public final Object call() {
                                byte b6 = b5;
                                HostDispatcher hostDispatcher = this.b;
                                switch (b6) {
                                    case 0:
                                        ICarHost iCarHost = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost);
                                        return IAppHost.Stub.asInterface(iCarHost.getHost("app"));
                                    case 1:
                                        ICarHost iCarHost2 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost2);
                                        return IConstraintHost.Stub.asInterface(iCarHost2.getHost(CarContext.CONSTRAINT_SERVICE));
                                    case 2:
                                        ICarHost iCarHost3 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost3);
                                        return ISuggestionHost.Stub.asInterface(iCarHost3.getHost(CarContext.SUGGESTION_SERVICE));
                                    case 3:
                                        ICarHost iCarHost4 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost4);
                                        return IMediaPlaybackHost.Stub.asInterface(iCarHost4.getHost(CarContext.MEDIA_PLAYBACK_SERVICE));
                                    default:
                                        ICarHost iCarHost5 = hostDispatcher.a;
                                        Objects.requireNonNull(iCarHost5);
                                        return INavigationHost.Stub.asInterface(iCarHost5.getHost("navigation"));
                                }
                            }
                        });
                        this.d = iNavigationHost2;
                        return iNavigationHost2;
                    }
                    break;
            }
            throw new InvalidParameterException("Invalid host type: ".concat(str));
        } catch (pi0 unused) {
            Log.e("CarApp.Dispatch", "Host threw an exception when attempting to retrieve host service");
            return null;
        }
    }

    public <ServiceT, ReturnT> void dispatch(String str, String str2, HostCall<ServiceT, ReturnT> hostCall) {
        androidx.car.app.utils.f.d(str2, new ni0(this, str, str2, hostCall, (byte) 0));
    }

    public <ServiceT, ReturnT> ReturnT dispatchForResult(String str, String str2, HostCall<ServiceT, ReturnT> hostCall) {
        return (ReturnT) androidx.car.app.utils.f.e(str2, new ni0(this, str, str2, hostCall, (byte) 1));
    }

    public void setCarHost(ICarHost iCarHost) {
        h22.a();
        h22.a();
        this.b = null;
        this.d = null;
        this.a = iCarHost;
    }
}
