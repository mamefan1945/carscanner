package defpackage;

import android.app.Activity;
import android.content.Context;
import android.graphics.Rect;
import android.location.Location;
import android.os.Build;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import android.view.View;
import android.view.ViewGroup;
import android.view.WindowInsetsController;
import android.view.animation.Animation;
import androidx.appcompat.app.i;
import androidx.constraintlayout.core.motion.utils.DifferentialInterpolator;
import androidx.core.view.OnApplyWindowInsetsListener;
import androidx.core.view.ViewCompat;
import androidx.core.view.ViewPropertyAnimatorUpdateListener;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.b;
import androidx.lifecycle.LifecycleOwner;
import androidx.sqlite.db.SupportSQLiteProgram;
import androidx.sqlite.db.SupportSQLiteQuery;
import androidx.window.WindowSdkExtensions;
import androidx.window.layout.WindowInfoTracker;
import com.google.android.gms.ads.AdError;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.common.util.BiConsumer;
import com.google.android.gms.dynamic.IObjectWrapper;
import com.google.android.gms.location.LastLocationRequest;
import com.google.android.gms.maps.model.Tile;
import com.google.android.gms.maps.model.TileOverlayOptions;
import com.google.android.gms.maps.model.TileProvider;
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import com.google.android.material.internal.ScrimInsetsFrameLayout;
import java.lang.ref.WeakReference;
import java.util.ArrayList;
import java.util.Iterator;
import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k11 implements DifferentialInterpolator, OnApplyWindowInsetsListener, SupportSQLiteQuery, nd2, ViewPropertyAnimatorUpdateListener, WindowInfoTracker, d91, me, RemoteCall, ke, TileProvider, OnCompleteListener, az0 {
    public final /* synthetic */ byte a;
    public final Object b;

    public k11(it2 it2Var) {
        kt2 jt2Var;
        this.a = (byte) 25;
        this.b = new ArrayList();
        try {
            Parcel parcelM1 = it2Var.m1(it2Var.i1(), 2);
            parcelM1.readString();
            parcelM1.recycle();
        } catch (RemoteException e) {
            li3.d("", e);
        }
        try {
            Parcel parcelM2 = it2Var.m1(it2Var.i1(), 3);
            ArrayList arrayList = parcelM2.readArrayList(sq2.a);
            parcelM2.recycle();
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                if (obj instanceof IBinder) {
                    IBinder iBinder = (IBinder) obj;
                    IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdImage");
                    jt2Var = iInterfaceQueryLocalInterface instanceof kt2 ? (kt2) iInterfaceQueryLocalInterface : new jt2(iBinder);
                } else {
                    jt2Var = null;
                }
                if (jt2Var != null) {
                    ((ArrayList) this.b).add(new lt2(jt2Var));
                }
            }
        } catch (RemoteException e2) {
            li3.d("", e2);
        }
    }

    @Override // androidx.window.layout.WindowInfoTracker
    public Flow a(Activity activity) {
        xi xiVarB = wm3.b(new t2((Object) this, (Object) activity, (Continuation) null, (byte) 8));
        uz uzVar = uz.INSTANCE;
        return ka0.b(xiVarB, av0.dispatcher);
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public void accept(Object obj, Object obj2) {
        byte b = this.a;
        Object obj3 = this.b;
        TaskCompletionSource taskCompletionSource = (TaskCompletionSource) obj2;
        switch (b) {
            case 18:
                ((BiConsumer) obj3).accept((Api.AnyClient) obj, taskCompletionSource);
                return;
            case 21:
                Api api = al2.k;
                rk2 rk2Var = (rk2) ((ij2) obj).d();
                Parcel parcelObtain = Parcel.obtain();
                parcelObtain.writeInterfaceToken(rk2Var.c);
                int i = vj2.a;
                parcelObtain.writeInt(1);
                ((hj2) obj3).writeToParcel(parcelObtain, 0);
                try {
                    rk2Var.b.transact(1, parcelObtain, null, 1);
                    parcelObtain.recycle();
                    taskCompletionSource.setResult(null);
                    return;
                } catch (Throwable th) {
                    parcelObtain.recycle();
                    throw th;
                }
            case 22:
                Api api2 = cl2.k;
                tk2 tk2Var = (tk2) ((dl2) obj).d();
                g12 g12Var = (g12) obj3;
                Parcel parcelObtain2 = Parcel.obtain();
                parcelObtain2.writeInterfaceToken(tk2Var.c);
                int i2 = vj2.a;
                if (g12Var == null) {
                    parcelObtain2.writeInt(0);
                } else {
                    parcelObtain2.writeInt(1);
                    g12Var.writeToParcel(parcelObtain2, 0);
                }
                try {
                    tk2Var.b.transact(1, parcelObtain2, null, 1);
                    parcelObtain2.recycle();
                    taskCompletionSource.setResult(null);
                    return;
                } catch (Throwable th2) {
                    parcelObtain2.recycle();
                    throw th2;
                }
            case 27:
                Api.ClientKey clientKey = mu2.k;
                ((e73) obj).t((LastLocationRequest) obj3, taskCompletionSource);
                return;
            default:
                Api.ClientKey clientKey2 = mu2.k;
                ((e73) obj).m((Location) obj3, taskCompletionSource);
                return;
        }
    }

    @Override // defpackage.nd2
    public Animation b(Context context) {
        return (Animation) this.b;
    }

    @Override // androidx.sqlite.db.SupportSQLiteQuery
    public void bindTo(SupportSQLiteProgram supportSQLiteProgram) {
        xz1 xz1Var = (xz1) this.b;
        int length = xz1Var.d.length;
        for (int i = 1; i < length; i++) {
            int i2 = xz1Var.d[i];
            if (i2 == 1) {
                supportSQLiteProgram.bindLong(i, xz1Var.e[i]);
            } else if (i2 == 2) {
                supportSQLiteProgram.bindDouble(i, xz1Var.f[i]);
            } else if (i2 == 3) {
                String str = xz1Var.g[i];
                str.getClass();
                supportSQLiteProgram.bindString(i, str);
            } else if (i2 == 4) {
                byte[] bArr = xz1Var.h[i];
                bArr.getClass();
                supportSQLiteProgram.bindBlob(i, bArr);
            } else if (i2 == 5) {
                supportSQLiteProgram.bindNull(i);
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public qt c(j52 j52Var, ss ssVar) {
        p81 p81Var;
        if (ssVar instanceof p81) {
            p81Var = (p81) ssVar;
            int i = p81Var.f;
            if ((i & Integer.MIN_VALUE) != 0) {
                p81Var.f = i - Integer.MIN_VALUE;
            } else {
                p81Var = new p81(this, ssVar);
            }
        } else {
            p81Var = new p81(this, ssVar);
        }
        Object obj = p81Var.d;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = p81Var.f;
        if (i2 == 0) {
            d72.y(obj);
            xx1 xx1Var = (xx1) this.b;
            p81Var.f = 1;
            if (xx1Var.collect(j52Var, p81Var) == qtVar) {
                return qtVar;
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        throw new tp();
    }

    public void d(ao aoVar) {
        pn2 pn2Var = (pn2) this.b;
        pn2Var.a = aoVar;
        Iterator it = pn2Var.c.iterator();
        while (it.hasNext()) {
            ((ok2) it.next()).b();
        }
        pn2Var.c.clear();
        pn2Var.b = null;
    }

    @Override // defpackage.az0
    public void f(AdError adError) {
        try {
            fw2 fw2Var = (fw2) this.b;
            j73 j73VarA = adError.a();
            Parcel parcelI1 = fw2Var.i1();
            sq2.c(parcelI1, j73VarA);
            fw2Var.n1(parcelI1, 3);
        } catch (RemoteException e) {
            li3.d("", e);
        }
    }

    @Override // androidx.sqlite.db.SupportSQLiteQuery
    public int getArgCount() {
        return ((xz1) this.b).d.length;
    }

    @Override // androidx.sqlite.db.SupportSQLiteQuery
    public String getSql() {
        return ((xz1) this.b).b;
    }

    @Override // com.google.android.gms.maps.model.TileProvider
    public Tile getTile(int i, int i2, int i3) {
        try {
            return ((zq2) this.b).s0(i, i2, i3);
        } catch (RemoteException unused) {
            return null;
        }
    }

    @Override // androidx.core.view.ViewPropertyAnimatorUpdateListener
    public void onAnimationUpdate(View view) {
        ((View) ((i) this.b).e.getParent()).invalidate();
    }

    @Override // androidx.core.view.OnApplyWindowInsetsListener
    public WindowInsetsCompat onApplyWindowInsets(View view, WindowInsetsCompat windowInsetsCompat) {
        ScrimInsetsFrameLayout scrimInsetsFrameLayout = (ScrimInsetsFrameLayout) this.b;
        Rect rect = scrimInsetsFrameLayout.b;
        if (rect == null) {
            rect = new Rect();
            scrimInsetsFrameLayout.b = rect;
        }
        rect.set(windowInsetsCompat.getSystemWindowInsetLeft(), windowInsetsCompat.getSystemWindowInsetTop(), windowInsetsCompat.getSystemWindowInsetRight(), windowInsetsCompat.getSystemWindowInsetBottom());
        scrimInsetsFrameLayout.onInsetsChanged(windowInsetsCompat);
        scrimInsetsFrameLayout.setWillNotDraw(!windowInsetsCompat.hasSystemWindowInsets() || scrimInsetsFrameLayout.a == null);
        ViewCompat.postInvalidateOnAnimation(scrimInsetsFrameLayout);
        return windowInsetsCompat.consumeSystemWindowInsets();
    }

    @Override // com.google.android.gms.tasks.OnCompleteListener
    public /* synthetic */ void onComplete(Task task) {
        bs2 bs2Var = (bs2) this.b;
        if (task.isSuccessful()) {
            bs2Var.a(Status.RESULT_SUCCESS);
            return;
        }
        if (task.isCanceled()) {
            bs2Var.setFailedResult(Status.RESULT_CANCELED);
            return;
        }
        Exception exception = task.getException();
        if (exception instanceof r7) {
            bs2Var.setFailedResult(((r7) exception).a());
        } else {
            bs2Var.setFailedResult(Status.RESULT_INTERNAL_ERROR);
        }
    }

    public /* synthetic */ k11(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    public k11(TileOverlayOptions tileOverlayOptions) {
        this.a = (byte) 23;
        this.b = tileOverlayOptions.a;
    }

    public k11(vt2 vt2Var) {
        Context context;
        this.a = (byte) 26;
        this.b = vt2Var;
        try {
            Parcel parcelM1 = vt2Var.m1(vt2Var.i1(), 9);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelM1.readStrongBinder());
            parcelM1.recycle();
            context = (Context) m81.l1(iObjectWrapperK1);
        } catch (RemoteException | NullPointerException e) {
            li3.d("", e);
            context = null;
        }
        if (context != null) {
            yy0 yy0Var = new yy0(context);
            try {
                vt2 vt2Var2 = (vt2) this.b;
                m81 m81Var = new m81(yy0Var);
                Parcel parcelI1 = vt2Var2.i1();
                sq2.e(parcelI1, m81Var);
                Parcel parcelM2 = vt2Var2.m1(parcelI1, 10);
                parcelM2.readInt();
                parcelM2.recycle();
            } catch (RemoteException e2) {
                li3.d("", e2);
            }
        }
    }

    public k11(LifecycleOwner lifecycleOwner) {
        this.a = (byte) 12;
        lifecycleOwner.getClass();
        this.b = new WeakReference(lifecycleOwner);
    }

    public k11(ViewGroup viewGroup) {
        this.a = (byte) 11;
        this.b = viewGroup.getOverlay();
    }

    public k11(ag2 ag2Var, we2 we2Var, WindowSdkExtensions windowSdkExtensions) {
        this.a = (byte) 14;
        windowSdkExtensions.getClass();
        this.b = we2Var;
    }

    public k11(View view) {
        this.a = (byte) 7;
        if (Build.VERSION.SDK_INT >= 30) {
            b bVar = new b(view);
            bVar.h = view;
            this.b = bVar;
            return;
        }
        this.b = new bg0(view);
    }

    public k11(WindowInsetsController windowInsetsController) {
        this.a = (byte) 7;
        b bVar = new b(null);
        bVar.i = windowInsetsController;
        this.b = bVar;
    }

    public k11(int i) {
        this.a = (byte) 1;
        this.b = ia3.a(new int[i]);
    }
}
