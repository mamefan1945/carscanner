package defpackage;

import android.R;
import android.app.PendingIntent;
import android.content.ComponentName;
import android.content.Context;
import android.content.pm.PackageManager;
import android.content.pm.ServiceInfo;
import android.graphics.Bitmap;
import android.graphics.BitmapShader;
import android.graphics.Shader;
import android.graphics.drawable.AnimationDrawable;
import android.graphics.drawable.BitmapDrawable;
import android.graphics.drawable.ClipDrawable;
import android.graphics.drawable.Drawable;
import android.graphics.drawable.LayerDrawable;
import android.graphics.drawable.ShapeDrawable;
import android.graphics.drawable.shapes.RoundRectShape;
import android.os.Bundle;
import android.os.Handler;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Looper;
import android.os.Parcel;
import android.os.RemoteException;
import android.util.AttributeSet;
import android.util.Log;
import android.view.Choreographer;
import android.view.View;
import android.view.ViewGroup;
import android.widget.AbsSeekBar;
import androidx.constraintlayout.core.PriorityGoalRow;
import androidx.constraintlayout.core.SolverVariable;
import androidx.core.view.OnApplyWindowInsetsListener;
import androidx.core.view.WindowInsetsCompat;
import androidx.dynamicanimation.animation.FrameCallbackScheduler;
import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentManager;
import androidx.lifecycle.Lifecycle;
import androidx.room.RoomDatabase;
import androidx.window.embedding.EmbeddingRule;
import androidx.work.impl.model.WorkGenerationalId;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecKt;
import com.bumptech.glide.RequestManager;
import com.bumptech.glide.manager.RequestManagerTreeNode;
import com.bumptech.glide.manager.b;
import com.bumptech.glide.util.Preconditions;
import com.bumptech.glide.util.Util;
import com.google.android.datatransport.runtime.backends.BackendFactory;
import com.google.android.datatransport.runtime.backends.TransportBackendDiscovery;
import com.google.android.gms.ads.AdError;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.common.api.internal.a;
import com.google.android.gms.common.api.internal.zaaa;
import com.google.android.gms.common.internal.ICancelToken;
import com.google.android.gms.location.CurrentLocationRequest;
import com.google.android.gms.location.LocationRequest;
import com.google.android.gms.tasks.CancellationToken;
import com.google.android.gms.tasks.OnCompleteListener;
import com.google.android.gms.tasks.OnTokenCanceledListener;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import com.google.android.material.floatingactionbutton.ExtendedFloatingActionButton;
import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.lang.reflect.InvocationTargetException;
import java.nio.channels.FileChannel;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.IdentityHashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class g9 implements e50, FrameCallbackScheduler, w70, tl0, RequestManagerTreeNode, vx1, OnApplyWindowInsetsListener, OnCompleteListener, x23, az0, RemoteCall, yl3 {
    public static final int[] d = {R.attr.indeterminateDrawable, R.attr.progressDrawable};
    public static final un0 e = new un0(2);
    public final /* synthetic */ byte a;
    public Object b;
    public Object c;

    public g9(byte b) {
        this.a = b;
        switch (b) {
            case 2:
                this.b = Choreographer.getInstance();
                this.c = Looper.myLooper();
                break;
            case 5:
                this.b = new HashMap();
                this.c = new kz((byte) 0);
                break;
            case 8:
                this.b = new jb(0);
                this.c = new HashMap();
                break;
            case 24:
                this.b = new ArrayList();
                this.c = new ArrayList();
                new ArrayList();
                break;
            default:
                this.b = new HashMap();
                this.c = new HashMap();
                break;
        }
    }

    public Drawable A(Drawable drawable, boolean z) {
        if (!(drawable instanceof LayerDrawable)) {
            if (!(drawable instanceof BitmapDrawable)) {
                return drawable;
            }
            BitmapDrawable bitmapDrawable = (BitmapDrawable) drawable;
            Bitmap bitmap = bitmapDrawable.getBitmap();
            if (((Bitmap) this.c) == null) {
                this.c = bitmap;
            }
            ShapeDrawable shapeDrawable = new ShapeDrawable(new RoundRectShape(new float[]{5.0f, 5.0f, 5.0f, 5.0f, 5.0f, 5.0f, 5.0f, 5.0f}, null, null));
            shapeDrawable.getPaint().setShader(new BitmapShader(bitmap, Shader.TileMode.REPEAT, Shader.TileMode.CLAMP));
            shapeDrawable.getPaint().setColorFilter(bitmapDrawable.getPaint().getColorFilter());
            return z ? new ClipDrawable(shapeDrawable, 3, 1) : shapeDrawable;
        }
        LayerDrawable layerDrawable = (LayerDrawable) drawable;
        int numberOfLayers = layerDrawable.getNumberOfLayers();
        Drawable[] drawableArr = new Drawable[numberOfLayers];
        for (int i = 0; i < numberOfLayers; i++) {
            int id = layerDrawable.getId(i);
            drawableArr[i] = A(layerDrawable.getDrawable(i), id == 16908301 || id == 16908303);
        }
        LayerDrawable layerDrawable2 = new LayerDrawable(drawableArr);
        for (int i2 = 0; i2 < numberOfLayers; i2++) {
            layerDrawable2.setId(i2, layerDrawable.getId(i2));
            layerDrawable2.setLayerGravity(i2, layerDrawable.getLayerGravity(i2));
            layerDrawable2.setLayerWidth(i2, layerDrawable.getLayerWidth(i2));
            layerDrawable2.setLayerHeight(i2, layerDrawable.getLayerHeight(i2));
            layerDrawable2.setLayerInsetLeft(i2, layerDrawable.getLayerInsetLeft(i2));
            layerDrawable2.setLayerInsetRight(i2, layerDrawable.getLayerInsetRight(i2));
            layerDrawable2.setLayerInsetTop(i2, layerDrawable.getLayerInsetTop(i2));
            layerDrawable2.setLayerInsetBottom(i2, layerDrawable.getLayerInsetBottom(i2));
            layerDrawable2.setLayerInsetStart(i2, layerDrawable.getLayerInsetStart(i2));
            layerDrawable2.setLayerInsetEnd(i2, layerDrawable.getLayerInsetEnd(i2));
        }
        return layerDrawable2;
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public Object mo70a() {
        return new iu2((Context) ((qw2) ((qw2) this.b).b).b, (y73) ((x23) this.c).mo70a());
    }

    /* JADX WARN: Code duplicated, block: B:41:0x014a  */
    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public void accept(Object obj, Object obj2) {
        boolean z;
        int i;
        TaskCompletionSource taskCompletionSource = (TaskCompletionSource) obj2;
        e73 e73Var = (e73) obj;
        switch (this.a) {
            case 27:
                Api.ClientKey clientKey = mu2.k;
                CurrentLocationRequest currentLocationRequest = (CurrentLocationRequest) this.b;
                CancellationToken cancellationToken = (CancellationToken) this.c;
                e73Var.getClass();
                final byte b = 1;
                final ICancelToken bm3Var = null;
                if (!e73Var.r(qi3.zzj)) {
                    final byte b2 = 0;
                    if (!e73Var.r(qi3.zze)) {
                        ListenerHolder listenerHolderB = a.b(new b53(e73Var, taskCompletionSource), "GetCurrentLocation", ka3.zza);
                        ListenerHolder.ListenerKey listenerKey = listenerHolderB.getListenerKey();
                        Objects.requireNonNull(listenerKey);
                        k23 k23Var = new k23(listenerHolderB, taskCompletionSource);
                        TaskCompletionSource taskCompletionSource2 = new TaskCompletionSource();
                        LocationRequest.Builder builder = new LocationRequest.Builder(currentLocationRequest.getPriority(), 0L);
                        builder.setMinUpdateIntervalMillis(0L);
                        builder.setDurationMillis(currentLocationRequest.getDurationMillis());
                        builder.setGranularity(currentLocationRequest.getGranularity());
                        builder.setMaxUpdateAgeMillis(currentLocationRequest.getMaxUpdateAgeMillis());
                        builder.l = currentLocationRequest.e;
                        int i2 = currentLocationRequest.f;
                        if (i2 == 0 || i2 == 1) {
                            z = true;
                        } else {
                            i = 2;
                            if (i2 == 2) {
                                z = true;
                            } else {
                                z = false;
                            }
                            e03.c(z, "throttle behavior %d must be a ThrottleBehavior.THROTTLE_* constant", Integer.valueOf(i));
                            builder.k = i2;
                            builder.setWaitForAccurateLocation(true);
                            builder.m = currentLocationRequest.g;
                            e73Var.v(k23Var, builder.build(), taskCompletionSource2);
                            taskCompletionSource2.getTask().addOnCompleteListener(new lw2(taskCompletionSource));
                            if (cancellationToken != null) {
                                cancellationToken.onCanceledRequested(new k23(e73Var, listenerKey));
                            }
                        }
                        i = i2;
                        e03.c(z, "throttle behavior %d must be a ThrottleBehavior.THROTTLE_* constant", Integer.valueOf(i));
                        builder.k = i2;
                        builder.setWaitForAccurateLocation(true);
                        builder.m = currentLocationRequest.g;
                        e73Var.v(k23Var, builder.build(), taskCompletionSource2);
                        taskCompletionSource2.getTask().addOnCompleteListener(new lw2(taskCompletionSource));
                        if (cancellationToken != null) {
                            cancellationToken.onCanceledRequested(new k23(e73Var, listenerKey));
                        }
                    } else {
                        dm3 dm3Var = (dm3) e73Var.d();
                        y43 y43Var = new y43(taskCompletionSource, (byte) 1);
                        Parcel parcelI1 = dm3Var.i1();
                        pz2.b(parcelI1, currentLocationRequest);
                        parcelI1.writeStrongBinder(y43Var);
                        Parcel parcelJ1 = dm3Var.j1(parcelI1, 87);
                        IBinder strongBinder = parcelJ1.readStrongBinder();
                        int i3 = kj0.b;
                        if (strongBinder != null) {
                            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.common.internal.ICancelToken");
                            bm3Var = iInterfaceQueryLocalInterface instanceof ICancelToken ? (ICancelToken) iInterfaceQueryLocalInterface : new bm3(strongBinder, "com.google.android.gms.common.internal.ICancelToken", (byte) 1);
                        }
                        parcelJ1.recycle();
                        if (cancellationToken != null) {
                            cancellationToken.onCanceledRequested(new OnTokenCanceledListener() { // from class: s73
                                @Override // com.google.android.gms.tasks.OnTokenCanceledListener
                                public final /* synthetic */ void onCanceled() {
                                    switch (b2) {
                                        case 0:
                                            try {
                                                bm3Var.cancel();
                                            } catch (RemoteException unused) {
                                                return;
                                            }
                                            break;
                                        default:
                                            try {
                                                bm3Var.cancel();
                                            } catch (RemoteException unused2) {
                                                return;
                                            }
                                            break;
                                    }
                                }
                            });
                        }
                    }
                } else {
                    dm3 dm3Var2 = (dm3) e73Var.d();
                    a83 a83Var = new a83(4, null, new y43(taskCompletionSource, (byte) 1), null, null);
                    Parcel parcelI2 = dm3Var2.i1();
                    pz2.b(parcelI2, currentLocationRequest);
                    pz2.b(parcelI2, a83Var);
                    Parcel parcelJ2 = dm3Var2.j1(parcelI2, 92);
                    IBinder strongBinder2 = parcelJ2.readStrongBinder();
                    int i4 = kj0.b;
                    if (strongBinder2 != null) {
                        IInterface iInterfaceQueryLocalInterface2 = strongBinder2.queryLocalInterface("com.google.android.gms.common.internal.ICancelToken");
                        bm3Var = iInterfaceQueryLocalInterface2 instanceof ICancelToken ? (ICancelToken) iInterfaceQueryLocalInterface2 : new bm3(strongBinder2, "com.google.android.gms.common.internal.ICancelToken", (byte) 1);
                    }
                    parcelJ2.recycle();
                    if (cancellationToken != null) {
                        cancellationToken.onCanceledRequested(new OnTokenCanceledListener() { // from class: s73
                            @Override // com.google.android.gms.tasks.OnTokenCanceledListener
                            public final /* synthetic */ void onCanceled() {
                                switch (b) {
                                    case 0:
                                        try {
                                            bm3Var.cancel();
                                        } catch (RemoteException unused) {
                                            return;
                                        }
                                        break;
                                    default:
                                        try {
                                            bm3Var.cancel();
                                        } catch (RemoteException unused2) {
                                            return;
                                        }
                                        break;
                                }
                            }
                        });
                    }
                }
                break;
            default:
                Api.ClientKey clientKey2 = mu2.k;
                e73Var.w((PendingIntent) this.b, (LocationRequest) this.c, taskCompletionSource);
                break;
        }
    }

    @Override // defpackage.e50
    public e50 b(Class cls, j81 j81Var) {
        ((HashMap) this.b).put(cls, j81Var);
        ((HashMap) this.c).remove(cls);
        return this;
    }

    @Override // defpackage.vx1
    public sx1 c(WorkSpec workSpec) {
        int i = tx1.a;
        return e(WorkSpecKt.generationalId(workSpec));
    }

    @Override // defpackage.w70
    public int d() {
        return ((ExtendedFloatingActionButton) this.c).h;
    }

    @Override // defpackage.vx1
    public sx1 e(WorkGenerationalId workGenerationalId) {
        sx1 sx1VarE;
        workGenerationalId.getClass();
        synchronized (this.c) {
            sx1VarE = ((wu0) this.b).e(workGenerationalId);
        }
        return sx1VarE;
    }

    @Override // defpackage.az0
    public void f(AdError adError) {
        tv2 tv2Var = (tv2) this.b;
        try {
            li3.b(((v3) this.c).getClass().getCanonicalName() + "failed to load mediation ad: ErrorCode = " + adError.getCode() + ". ErrorMessage = " + adError.getMessage() + ". ErrorDomain = " + adError.getDomain());
            tv2Var.l0(adError.a());
            tv2Var.u(adError.getCode(), adError.getMessage());
            tv2Var.R0(adError.getCode());
        } catch (RemoteException e2) {
            li3.d("", e2);
        }
    }

    @Override // defpackage.w70
    public int g() {
        ViewGroup.MarginLayoutParams marginLayoutParams;
        s70 s70Var = (s70) this.b;
        ExtendedFloatingActionButton extendedFloatingActionButton = (ExtendedFloatingActionButton) this.c;
        if (!(extendedFloatingActionButton.getParent() instanceof View)) {
            return s70Var.g();
        }
        View view = (View) extendedFloatingActionButton.getParent();
        ViewGroup.LayoutParams layoutParams = view.getLayoutParams();
        if (layoutParams == null || layoutParams.width != -2) {
            return (view.getWidth() - ((!(extendedFloatingActionButton.getLayoutParams() instanceof ViewGroup.MarginLayoutParams) || (marginLayoutParams = (ViewGroup.MarginLayoutParams) extendedFloatingActionButton.getLayoutParams()) == null) ? 0 : marginLayoutParams.leftMargin + marginLayoutParams.rightMargin)) - (view.getPaddingRight() + view.getPaddingLeft());
        }
        return s70Var.g();
    }

    @Override // defpackage.w70
    public int getHeight() {
        ViewGroup.MarginLayoutParams marginLayoutParams;
        ExtendedFloatingActionButton extendedFloatingActionButton = ((s70) this.b).b;
        ExtendedFloatingActionButton extendedFloatingActionButton2 = (ExtendedFloatingActionButton) this.c;
        int i = extendedFloatingActionButton2.n;
        if (i != -1) {
            return (i == 0 || i == -2) ? extendedFloatingActionButton.getMeasuredHeight() : i;
        }
        if (!(extendedFloatingActionButton2.getParent() instanceof View)) {
            return extendedFloatingActionButton.getMeasuredHeight();
        }
        View view = (View) extendedFloatingActionButton2.getParent();
        ViewGroup.LayoutParams layoutParams = view.getLayoutParams();
        if (layoutParams == null || layoutParams.height != -2) {
            return (view.getHeight() - ((!(extendedFloatingActionButton2.getLayoutParams() instanceof ViewGroup.MarginLayoutParams) || (marginLayoutParams = (ViewGroup.MarginLayoutParams) extendedFloatingActionButton2.getLayoutParams()) == null) ? 0 : marginLayoutParams.topMargin + marginLayoutParams.bottomMargin)) - (view.getPaddingBottom() + view.getPaddingTop());
        }
        return extendedFloatingActionButton.getMeasuredHeight();
    }

    @Override // defpackage.w70
    public ViewGroup.LayoutParams h() {
        int i = ((ExtendedFloatingActionButton) this.c).n;
        if (i == 0) {
            i = -2;
        }
        return new ViewGroup.LayoutParams(-1, i);
    }

    @Override // defpackage.vx1
    public boolean i(WorkGenerationalId workGenerationalId) {
        boolean zContainsKey;
        workGenerationalId.getClass();
        synchronized (this.c) {
            zContainsKey = ((wu0) this.b).a.containsKey(workGenerationalId);
        }
        return zContainsKey;
    }

    @Override // defpackage.w70
    public int j() {
        return ((ExtendedFloatingActionButton) this.c).g;
    }

    @Override // defpackage.vx1
    public sx1 k(WorkGenerationalId workGenerationalId) {
        sx1 sx1VarK;
        workGenerationalId.getClass();
        synchronized (this.c) {
            sx1VarK = ((wu0) this.b).k(workGenerationalId);
        }
        return sx1VarK;
    }

    @Override // androidx.dynamicanimation.animation.FrameCallbackScheduler
    public void l(Runnable runnable) {
        ((Choreographer) this.b).postFrameCallback(new j7(runnable, (byte) 0));
    }

    @Override // androidx.dynamicanimation.animation.FrameCallbackScheduler
    public boolean m() {
        return Thread.currentThread() == ((Looper) this.c).getThread();
    }

    @Override // com.bumptech.glide.manager.RequestManagerTreeNode
    public Set n() {
        HashSet hashSet = new HashSet();
        t((FragmentManager) this.b, hashSet);
        return hashSet;
    }

    public void o(Object obj, String str) {
        int length = str.length();
        String strValueOf = String.valueOf(obj);
        StringBuilder sb = new StringBuilder(length + 1 + strValueOf.length());
        sb.append(str);
        sb.append("=");
        sb.append(strValueOf);
        ((ArrayList) this.b).add(sb.toString());
    }

    @Override // androidx.core.view.OnApplyWindowInsetsListener
    public WindowInsetsCompat onApplyWindowInsets(View view, WindowInsetsCompat windowInsetsCompat) {
        sd2 sd2Var = (sd2) this.b;
        td2 td2Var = (td2) this.c;
        td2 td2Var2 = new td2();
        td2Var2.start = td2Var.start;
        td2Var2.top = td2Var.top;
        td2Var2.end = td2Var.end;
        td2Var2.bottom = td2Var.bottom;
        return sd2Var.a(view, windowInsetsCompat, td2Var2);
    }

    @Override // com.google.android.gms.tasks.OnCompleteListener
    public void onComplete(Task task) {
        ((zaaa) this.c).b.remove((TaskCompletionSource) this.b);
    }

    public void p(EmbeddingRule embeddingRule, boolean z) {
        HashMap map = (HashMap) this.c;
        embeddingRule.getClass();
        jb jbVar = (jb) this.b;
        if (jbVar.contains(embeddingRule)) {
            return;
        }
        String tag = embeddingRule.getTag();
        if (tag == null) {
            jbVar.add(embeddingRule);
            return;
        }
        if (!map.containsKey(tag)) {
            map.put(tag, embeddingRule);
            jbVar.add(embeddingRule);
        } else {
            if (z) {
                jj1.h(b2.q("Duplicated tag: ", tag, ". Tag must be unique among all registered rules"));
                return;
            }
            d72.c(jbVar).remove((EmbeddingRule) map.get(tag));
            map.put(tag, embeddingRule);
            jbVar.add(embeddingRule);
        }
    }

    public void q() {
        int[] iArr = (int[]) this.b;
        if (iArr != null) {
            Arrays.fill(iArr, -1);
        }
        this.c = null;
    }

    public void r(int i) {
        int[] iArr = (int[]) this.b;
        if (iArr == null) {
            int[] iArr2 = new int[Math.max(i, 10) + 1];
            this.b = iArr2;
            Arrays.fill(iArr2, -1);
        } else if (i >= iArr.length) {
            int length = iArr.length;
            while (length <= i) {
                length *= 2;
            }
            int[] iArr3 = new int[length];
            this.b = iArr3;
            System.arraycopy(iArr, 0, iArr3, 0, iArr.length);
            int[] iArr4 = (int[]) this.b;
            Arrays.fill(iArr4, iArr.length, iArr4.length, -1);
        }
    }

    @Override // defpackage.vx1
    public List remove(String str) {
        List listRemove;
        str.getClass();
        synchronized (this.c) {
            listRemove = ((wu0) this.b).remove(str);
        }
        return listRemove;
    }

    /* JADX WARN: Code duplicated, block: B:16:0x003e  */
    /* JADX WARN: Code duplicated, block: B:17:0x0046  */
    /* JADX WARN: Code duplicated, block: B:20:0x0059  */
    public BackendFactory s(String str) {
        Bundle bundle;
        Object obj;
        Map map = (Map) this.c;
        if (map == null) {
            Context context = (Context) this.b;
            try {
                PackageManager packageManager = context.getPackageManager();
                if (packageManager == null) {
                    Log.w("BackendRegistry", "Context has no PackageManager.");
                } else {
                    ServiceInfo serviceInfo = packageManager.getServiceInfo(new ComponentName(context, (Class<?>) TransportBackendDiscovery.class), 128);
                    if (serviceInfo == null) {
                        Log.w("BackendRegistry", "TransportBackendDiscovery has no service info.");
                    } else {
                        bundle = serviceInfo.metaData;
                    }
                    if (bundle == null) {
                        Log.w("BackendRegistry", "Could not retrieve metadata, returning empty list of transport backends.");
                        map = Collections.EMPTY_MAP;
                    } else {
                        HashMap map2 = new HashMap();
                        for (String str2 : bundle.keySet()) {
                            obj = bundle.get(str2);
                            if (!(obj instanceof String) && str2.startsWith("backend:")) {
                                for (String str3 : ((String) obj).split(",", -1)) {
                                    String strTrim = str3.trim();
                                    if (!strTrim.isEmpty()) {
                                        map2.put(strTrim, str2.substring(8));
                                    }
                                }
                            }
                        }
                        map = map2;
                    }
                    this.c = map;
                }
            } catch (PackageManager.NameNotFoundException unused) {
                Log.w("BackendRegistry", "Application info not found.");
            }
            bundle = null;
            if (bundle == null) {
                Log.w("BackendRegistry", "Could not retrieve metadata, returning empty list of transport backends.");
                map = Collections.EMPTY_MAP;
            } else {
                HashMap map3 = new HashMap();
                while (r6.hasNext()) {
                    obj = bundle.get(str2);
                    if (!(obj instanceof String)) {
                    }
                }
                map = map3;
            }
            this.c = map;
        }
        String str4 = (String) map.get(str);
        if (str4 == null) {
            return null;
        }
        try {
            return (BackendFactory) Class.forName(str4).asSubclass(BackendFactory.class).getDeclaredConstructor(null).newInstance(null);
        } catch (ClassNotFoundException e2) {
            Log.w("BackendRegistry", "Class " + str4 + " is not found.", e2);
            return null;
        } catch (IllegalAccessException e3) {
            Log.w("BackendRegistry", "Could not instantiate " + str4 + ".", e3);
            return null;
        } catch (InstantiationException e4) {
            Log.w("BackendRegistry", "Could not instantiate " + str4 + ".", e4);
            return null;
        } catch (NoSuchMethodException e5) {
            Log.w("BackendRegistry", "Could not instantiate ".concat(str4), e5);
            return null;
        } catch (InvocationTargetException e6) {
            Log.w("BackendRegistry", "Could not instantiate ".concat(str4), e6);
            return null;
        }
    }

    public void t(FragmentManager fragmentManager, HashSet hashSet) {
        List<Fragment> fragments = fragmentManager.getFragments();
        int size = fragments.size();
        for (int i = 0; i < size; i++) {
            Fragment fragment = fragments.get(i);
            t(fragment.getChildFragmentManager(), hashSet);
            b bVar = (b) this.c;
            Lifecycle lifecycle = fragment.getLifecycle();
            bVar.getClass();
            Util.assertMainThread();
            RequestManager requestManager = (RequestManager) bVar.a.get(lifecycle);
            if (requestManager != null) {
                hashSet.add(requestManager);
            }
        }
    }

    @Override // defpackage.tl0
    public ol0 toInstant() {
        throw new ql0(((String) this.b) + " when parsing an Instant from \"" + rl0.e(64, (String) this.c) + '\"');
    }

    public String toString() {
        int i = 0;
        switch (this.a) {
            case 17:
                StringBuilder sb = new StringBuilder(100);
                sb.append(this.c.getClass().getSimpleName());
                sb.append('{');
                ArrayList arrayList = (ArrayList) this.b;
                int size = arrayList.size();
                while (i < size) {
                    sb.append((String) arrayList.get(i));
                    if (i < size - 1) {
                        sb.append(", ");
                    }
                    i++;
                }
                sb.append('}');
                return sb.toString();
            case 18:
                String str = "[ ";
                if (((SolverVariable) this.b) != null) {
                    while (i < 9) {
                        str = str + ((SolverVariable) this.b).d[i] + " ";
                        i++;
                    }
                }
                StringBuilder sbU = b2.u(str, "] ");
                sbU.append((SolverVariable) this.b);
                return sbU.toString();
            default:
                return super.toString();
        }
    }

    public void u(AttributeSet attributeSet, int i) {
        AbsSeekBar absSeekBar = (AbsSeekBar) this.b;
        a32 a32VarF = a32.f(absSeekBar.getContext(), attributeSet, d, i);
        Drawable drawableC = a32VarF.c(0);
        if (drawableC != null) {
            if (drawableC instanceof AnimationDrawable) {
                AnimationDrawable animationDrawable = (AnimationDrawable) drawableC;
                int numberOfFrames = animationDrawable.getNumberOfFrames();
                AnimationDrawable animationDrawable2 = new AnimationDrawable();
                animationDrawable2.setOneShot(animationDrawable.isOneShot());
                for (int i2 = 0; i2 < numberOfFrames; i2++) {
                    Drawable drawableA = A(animationDrawable.getFrame(i2), true);
                    drawableA.setLevel(10000);
                    animationDrawable2.addFrame(drawableA, animationDrawable.getDuration(i2));
                }
                animationDrawable2.setLevel(10000);
                drawableC = animationDrawable2;
            }
            absSeekBar.setIndeterminateDrawable(drawableC);
        }
        Drawable drawableC2 = a32VarF.c(1);
        if (drawableC2 != null) {
            absSeekBar.setProgressDrawable(A(drawableC2, false));
        }
        a32VarF.g();
    }

    public void v() throws IOException {
        String str = (String) this.b;
        if (((FileChannel) this.c) != null) {
            return;
        }
        try {
            File file = new File(str);
            File parentFile = file.getParentFile();
            if (parentFile != null) {
                parentFile.mkdirs();
            }
            FileChannel channel = new FileOutputStream(file).getChannel();
            this.c = channel;
            if (channel != null) {
                channel.lock();
            }
        } catch (Throwable th) {
            FileChannel fileChannel = (FileChannel) this.c;
            if (fileChannel != null) {
                fileChannel.close();
            }
            this.c = null;
            v20.j(b2.q("Unable to lock file: '", str, "'."), th);
        }
    }

    public void w(int i, int i2) {
        int[] iArr = (int[]) this.b;
        if (iArr == null || i >= iArr.length) {
            return;
        }
        int i3 = i + i2;
        r(i3);
        int[] iArr2 = (int[]) this.b;
        System.arraycopy(iArr2, i, iArr2, i3, (iArr2.length - i) - i2);
        Arrays.fill((int[]) this.b, i, i3, -1);
        ArrayList arrayList = (ArrayList) this.c;
        if (arrayList == null) {
            return;
        }
        for (int size = arrayList.size() - 1; size >= 0; size--) {
            ox1 ox1Var = (ox1) ((ArrayList) this.c).get(size);
            int i4 = ox1Var.a;
            if (i4 >= i) {
                ox1Var.a = i4 + i2;
            }
        }
    }

    public void x(int i, int i2) {
        int[] iArr = (int[]) this.b;
        if (iArr == null || i >= iArr.length) {
            return;
        }
        int i3 = i + i2;
        r(i3);
        int[] iArr2 = (int[]) this.b;
        System.arraycopy(iArr2, i3, iArr2, i, (iArr2.length - i) - i2);
        int[] iArr3 = (int[]) this.b;
        Arrays.fill(iArr3, iArr3.length - i2, iArr3.length, -1);
        ArrayList arrayList = (ArrayList) this.c;
        if (arrayList == null) {
            return;
        }
        for (int size = arrayList.size() - 1; size >= 0; size--) {
            ox1 ox1Var = (ox1) ((ArrayList) this.c).get(size);
            int i4 = ox1Var.a;
            if (i4 >= i) {
                if (i4 < i3) {
                    ((ArrayList) this.c).remove(size);
                } else {
                    ox1Var.a = i4 - i2;
                }
            }
        }
    }

    public void y(tb0 tb0Var) {
        d70 d70Var = (d70) this.c;
        f72 f72Var = (f72) this.b;
        int i = tb0Var.b;
        if (i == 0) {
            d70Var.execute(new w23((Object) f72Var, (Object) tb0Var.a, (byte) 5));
        } else {
            d70Var.execute(new af(f72Var, i, (byte) 1));
        }
    }

    public void z(String str) {
        jz jzVar;
        synchronized (this) {
            try {
                jzVar = (jz) Preconditions.checkNotNull(((HashMap) this.b).get(str));
                int i = jzVar.b;
                if (i < 1) {
                    throw new IllegalStateException("Cannot release a lock that is not held, safeKey: " + str + ", interestedThreads: " + jzVar.b);
                }
                int i2 = i - 1;
                jzVar.b = i2;
                if (i2 == 0) {
                    jz jzVar2 = (jz) ((HashMap) this.b).remove(str);
                    if (!jzVar2.equals(jzVar)) {
                        throw new IllegalStateException("Removed the wrong lock, expected to remove: " + jzVar + ", but actually removed: " + jzVar2 + ", safeKey: " + str);
                    }
                    ((kz) this.c).c(jzVar2);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        jzVar.a.unlock();
    }

    @Override // defpackage.yl3
    public Object zzb() {
        mz2 mz2Var = (mz2) ((xl3) this.b).zzb();
        Handler handler = w33.zza;
        gw.v(handler);
        return new zy2(mz2Var, handler, ((xq2) this.c).zzb());
    }

    public /* synthetic */ g9(Object obj, Object obj2, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
    }

    public /* synthetic */ g9(Object obj, Object obj2, byte b, boolean z) {
        this.a = b;
        this.c = obj;
        this.b = obj2;
    }

    public /* synthetic */ g9(Object obj) {
        this.a = (byte) 17;
        this.c = obj;
        this.b = new ArrayList();
    }

    public g9(RoomDatabase roomDatabase) {
        this.a = (byte) 14;
        this.b = roomDatabase;
        Set setNewSetFromMap = Collections.newSetFromMap(new IdentityHashMap());
        setNewSetFromMap.getClass();
        this.c = setNewSetFromMap;
    }

    public g9(String str) {
        this.a = (byte) 9;
        str.getClass();
        this.b = str.concat(".lck");
    }

    public g9(PriorityGoalRow priorityGoalRow) {
        this.a = (byte) 18;
        this.c = priorityGoalRow;
    }

    public g9(AbsSeekBar absSeekBar) {
        this.a = (byte) 0;
        this.b = absSeekBar;
    }

    public /* synthetic */ g9(byte b, boolean z) {
        this.a = b;
    }

    public g9(wu0 wu0Var) {
        this.a = (byte) 20;
        this.b = wu0Var;
        this.c = new Object();
    }

    public g9(Context context) {
        this.a = (byte) 16;
        this.c = null;
        this.b = context;
    }

    public g9(ArrayList arrayList, ArrayList arrayList2) {
        this.a = (byte) 11;
        int size = arrayList.size();
        this.b = new int[size];
        this.c = new float[size];
        for (int i = 0; i < size; i++) {
            ((int[]) this.b)[i] = ((Integer) arrayList.get(i)).intValue();
            ((float[]) this.c)[i] = ((Float) arrayList2.get(i)).floatValue();
        }
    }

    public g9(int i, int i2) {
        this.a = (byte) 11;
        this.b = new int[]{i, i2};
        this.c = new float[]{qf.HUE_RED, 1.0f};
    }

    public g9(int i, int i2, int i3) {
        this.a = (byte) 11;
        this.b = new int[]{i, i2, i3};
        this.c = new float[]{qf.HUE_RED, 0.5f, 1.0f};
    }
}
