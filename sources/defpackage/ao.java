package defpackage;

import android.app.Activity;
import android.app.Application;
import android.content.ClipDescription;
import android.content.Context;
import android.location.LocationManager;
import android.net.Uri;
import android.os.Parcel;
import android.os.RemoteException;
import android.view.ViewGroup;
import androidx.window.embedding.n;
import androidx.window.layout.WindowLayoutInfo;
import com.google.android.datatransport.Encoding;
import com.google.android.datatransport.TransportFactory;
import com.google.android.datatransport.runtime.TransportContext;
import com.google.android.datatransport.runtime.TransportRuntime;
import com.google.android.gms.ads.AdError;
import com.google.android.gms.maps.MapView;
import com.google.android.gms.maps.OnMapReadyCallback;
import com.google.android.material.floatingactionbutton.ExtendedFloatingActionButton;
import com.google.crypto.tink.internal.Field25519;
import java.util.Arrays;
import java.util.Set;
import java.util.WeakHashMap;
import java.util.concurrent.Executor;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.locks.ReentrantLock;
import java.util.regex.Matcher;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ao implements w70, gl0, TransportFactory, fz0, iz0, kz0, yl3, x23 {
    public static ao e;
    public final /* synthetic */ byte a;
    public Object b;
    public Object c;
    public Object d;

    public ao(ao aoVar) {
        this.a = (byte) 1;
        this.b = Arrays.copyOf((long[]) aoVar.b, 10);
        this.c = Arrays.copyOf((long[]) aoVar.c, 10);
        this.d = Arrays.copyOf((long[]) aoVar.d, 10);
    }

    public static void l(ao aoVar, y20 y20Var) {
        long[] jArr = (long[]) aoVar.b;
        ao aoVar2 = y20Var.a;
        long[] jArr2 = (long[]) aoVar2.b;
        long[] jArr3 = y20Var.b;
        Field25519.c(jArr, jArr2, jArr3);
        long[] jArr4 = (long[]) aoVar.c;
        long[] jArr5 = (long[]) aoVar2.c;
        long[] jArr6 = (long[]) aoVar2.d;
        Field25519.c(jArr4, jArr5, jArr6);
        Field25519.c((long[]) aoVar.d, jArr6, jArr3);
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public /* bridge */ /* synthetic */ Object mo70a() {
        Object objMo70a = ((x23) this.b).mo70a();
        return new u73((iu2) objMo70a, (y73) ((x23) this.c).mo70a(), (ml2) ((x23) this.d).mo70a());
    }

    @Override // defpackage.gl0
    public Uri b() {
        return (Uri) this.d;
    }

    @Override // com.google.android.datatransport.TransportFactory
    public b52 c(Encoding encoding, gy2 gy2Var) {
        Set set = (Set) this.b;
        if (set.contains(encoding)) {
            return new b52((TransportContext) this.c, encoding, gy2Var, (TransportRuntime) this.d);
        }
        jj1.k("%s is not supported byt this factory. Supported encodings are: %s.", new Object[]{encoding, set});
        return null;
    }

    @Override // defpackage.w70
    public int d() {
        return ((ExtendedFloatingActionButton) this.d).h;
    }

    @Override // defpackage.gl0
    public Uri e() {
        return (Uri) this.b;
    }

    @Override // defpackage.w70
    public int g() {
        int i = ((ExtendedFloatingActionButton) this.d).m;
        if (i == -1) {
            return ((g9) this.b).g();
        }
        return (i == 0 || i == -2) ? ((s70) this.c).g() : i;
    }

    @Override // defpackage.gl0
    public ClipDescription getDescription() {
        return (ClipDescription) this.c;
    }

    @Override // defpackage.w70
    public int getHeight() {
        int i = ((ExtendedFloatingActionButton) this.d).n;
        if (i == -1) {
            return ((g9) this.b).getHeight();
        }
        return (i == 0 || i == -2) ? ((s70) this.c).b.getMeasuredHeight() : i;
    }

    @Override // defpackage.w70
    public ViewGroup.LayoutParams h() {
        ExtendedFloatingActionButton extendedFloatingActionButton = (ExtendedFloatingActionButton) this.d;
        int i = extendedFloatingActionButton.m;
        if (i == 0) {
            i = -2;
        }
        int i2 = extendedFloatingActionButton.n;
        return new ViewGroup.LayoutParams(i, i2 != 0 ? i2 : -2);
    }

    @Override // defpackage.gl0
    public Object i() {
        return null;
    }

    @Override // defpackage.w70
    public int j() {
        return ((ExtendedFloatingActionButton) this.d).g;
    }

    public boolean k() {
        synchronized (this) {
            if (((AtomicBoolean) this.d).get()) {
                return false;
            }
            ((AtomicInteger) this.c).incrementAndGet();
            return true;
        }
    }

    public void m(OnMapReadyCallback onMapReadyCallback) {
        try {
            ug3 ug3Var = (ug3) this.c;
            en2 en2Var = new en2(onMapReadyCallback);
            Parcel parcelI1 = ug3Var.i1();
            qz2.d(parcelI1, en2Var);
            ug3Var.l1(parcelI1, 9);
        } catch (RemoteException e2) {
            ui2.g(e2);
        }
    }

    public dm0 n() {
        Matcher matcher = (Matcher) this.b;
        return wm3.l(matcher.start(), matcher.end());
    }

    public ao o() {
        CharSequence charSequence = (CharSequence) this.c;
        Matcher matcher = (Matcher) this.b;
        int iEnd = matcher.end() + (matcher.end() == matcher.start() ? 1 : 0);
        if (iEnd > charSequence.length()) {
            return null;
        }
        Matcher matcher2 = matcher.pattern().matcher(charSequence);
        matcher2.getClass();
        if (matcher2.find(iEnd)) {
            return new ao(matcher2, charSequence);
        }
        return null;
    }

    public void p(AdError adError) {
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdFailedToLoad with error. ErrorCode: " + adError.getCode() + ". ErrorMessage: " + adError.getMessage() + ". ErrorDomain: " + adError.getDomain());
        try {
            ((tv2) this.b).l0(adError.a());
        } catch (RemoteException e2) {
            li3.g("#007 Could not call remote method.", e2);
        }
    }

    public void q(AdError adError) {
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdFailedToLoad with error. ErrorCode: " + adError.getCode() + ". ErrorMessage: " + adError.getMessage() + ". ErrorDomain: " + adError.getDomain());
        try {
            ((tv2) this.b).l0(adError.a());
        } catch (RemoteException e2) {
            li3.g("#007 Could not call remote method.", e2);
        }
    }

    public void r(AdError adError) {
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdFailedToLoad with error. ErrorCode: " + adError.getCode() + ". ErrorMessage: " + adError.getMessage() + ". ErrorDomain: " + adError.getDomain());
        try {
            ((tv2) this.b).l0(adError.a());
        } catch (RemoteException e2) {
            li3.g("#007 Could not call remote method.", e2);
        }
    }

    public void s(Activity activity, WindowLayoutInfo windowLayoutInfo) {
        WeakHashMap weakHashMap = (WeakHashMap) this.d;
        activity.getClass();
        ReentrantLock reentrantLock = (ReentrantLock) this.c;
        reentrantLock.lock();
        try {
            if (windowLayoutInfo.equals((WindowLayoutInfo) weakHashMap.get(activity))) {
                reentrantLock.unlock();
                return;
            }
            reentrantLock.unlock();
            for (fv1 fv1Var : ((gv1) ((k11) this.b).b).b) {
                if (fv1Var.a.equals(activity)) {
                    fv1Var.c = windowLayoutInfo;
                    fv1Var.b.accept(windowLayoutInfo);
                }
            }
        } catch (Throwable th) {
            reentrantLock.unlock();
            throw th;
        }
    }

    public byte[] t() {
        long[] jArr = new long[10];
        long[] jArr2 = new long[10];
        long[] jArr3 = new long[10];
        Field25519.b(jArr, (long[]) this.d);
        Field25519.c(jArr2, (long[]) this.b, jArr);
        Field25519.c(jArr3, (long[]) this.c, jArr);
        byte[] bArrContract = Field25519.contract(jArr3);
        bArrContract[31] = (byte) (bArrContract[31] ^ ((Field25519.contract(jArr2)[0] & 1) << 7));
        return bArrContract;
    }

    public String toString() {
        switch (this.a) {
            case 11:
                StringBuilder sb = new StringBuilder(32);
                sb.append((String) this.b);
                sb.append('{');
                g9 g9Var = (g9) ((g9) this.c).c;
                String str = "";
                while (g9Var != null) {
                    Object obj = g9Var.b;
                    sb.append(str);
                    if (obj == null || !obj.getClass().isArray()) {
                        sb.append(obj);
                    } else {
                        String strDeepToString = Arrays.deepToString(new Object[]{obj});
                        sb.append((CharSequence) strDeepToString, 1, strDeepToString.length() - 1);
                    }
                    g9Var = (g9) g9Var.c;
                    str = ", ";
                }
                sb.append('}');
                return sb.toString();
            default:
                return super.toString();
        }
    }

    public void u() {
        synchronized (this) {
            ((AtomicInteger) this.c).decrementAndGet();
            if (((AtomicInteger) this.c).get() < 0) {
                throw new IllegalStateException("Unbalanced call to unblock() detected.");
            }
        }
    }

    @Override // defpackage.yl3
    public Object zzb() {
        Application application = (Application) ((aw) this.c).a;
        Executor executor = w33.zzb;
        gw.v(executor);
        return new v23(application, executor, (f23) ((xl3) this.d).zzb(), false);
    }

    @Override // defpackage.gl0
    public void f() {
    }

    public ao(tv2 tv2Var) {
        this.a = (byte) 13;
        this.b = tv2Var;
    }

    public ao(o73 o73Var, o73 o73Var2) {
        this.a = (byte) 12;
        this.b = o73Var;
        this.c = o73Var2;
    }

    public ao(MapView mapView, ug3 ug3Var) {
        this.a = (byte) 10;
        this.c = ug3Var;
        e03.g(mapView);
        this.b = mapView;
    }

    public ao(String str) {
        this.a = (byte) 11;
        g9 g9Var = new g9((byte) 23, false);
        this.c = g9Var;
        this.d = g9Var;
        this.b = str;
    }

    public ao(sm0 sm0Var) {
        this.a = (byte) 0;
        this.b = sm0Var;
        this.c = new AtomicInteger(0);
        this.d = new AtomicBoolean(false);
    }

    public ao(Context context, LocationManager locationManager) {
        this.a = (byte) 9;
        this.d = new v52();
        this.b = context;
        this.c = locationManager;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public ao(byte b) {
        this(new long[10], new long[10], new long[10], (byte) 1);
        this.a = b;
        switch (b) {
            case 4:
                this.b = new j21();
                break;
            default:
                break;
        }
    }

    public /* synthetic */ ao(Object obj, Object obj2, Object obj3, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
        this.d = obj3;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public ao(y20 y20Var) {
        this((byte) 1);
        this.a = (byte) 1;
        l(this, y20Var);
    }

    public ao(n nVar) {
        this.a = (byte) 3;
        this.d = nVar;
        y40 y40Var = y40.INSTANCE;
        this.b = y40Var;
        this.c = y40Var;
    }

    public ao(k11 k11Var) {
        this.a = (byte) 7;
        this.b = k11Var;
        this.c = new ReentrantLock();
        this.d = new WeakHashMap();
    }

    public ao(Matcher matcher, CharSequence charSequence) {
        this.a = (byte) 6;
        this.b = matcher;
        this.c = charSequence;
        this.d = new zv0(this);
    }

    public ao(ExtendedFloatingActionButton extendedFloatingActionButton, g9 g9Var, s70 s70Var) {
        this.a = (byte) 2;
        this.d = extendedFloatingActionButton;
        this.b = g9Var;
        this.c = s70Var;
    }
}
