package defpackage;

import android.content.ClipData;
import android.content.Context;
import android.content.Intent;
import android.database.Cursor;
import android.location.Location;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import android.util.Log;
import android.view.MenuItem;
import android.view.View;
import androidx.activity.OnBackPressedDispatcher;
import androidx.appcompat.widget.AppCompatEditText;
import androidx.car.app.CarContext;
import androidx.car.app.HostCall;
import androidx.car.app.IAppHost;
import androidx.car.app.ICarHost;
import androidx.car.app.Screen;
import androidx.car.app.ScreenManager;
import androidx.car.app.model.TemplateWrapper;
import androidx.core.app.SharedElementCallback;
import androidx.core.util.Predicate;
import androidx.core.view.ViewCompat;
import androidx.core.view.accessibility.AccessibilityViewCommand;
import androidx.drawerlayout.widget.DrawerLayout;
import androidx.fragment.app.FragmentResultListener;
import androidx.navigation.NavController;
import androidx.navigation.ui.NavigationUI;
import androidx.navigationevent.OnBackCompletedFallback;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import androidx.sqlite.db.framework.FrameworkSQLiteOpenHelperFactory;
import com.google.android.datatransport.Encoding;
import com.google.android.datatransport.cct.internal.LogResponse;
import com.google.android.datatransport.runtime.TransportContext;
import com.google.android.datatransport.runtime.logging.Logging;
import com.google.android.datatransport.runtime.retries.Function;
import com.google.android.datatransport.runtime.scheduling.jobscheduling.Uploader;
import com.google.android.datatransport.runtime.scheduling.jobscheduling.WorkInitializer;
import com.google.android.datatransport.runtime.scheduling.persistence.ClientHealthMetricsStore;
import com.google.android.datatransport.runtime.scheduling.persistence.EventStore;
import com.google.android.datatransport.runtime.scheduling.persistence.SQLiteEventStore;
import com.google.android.datatransport.runtime.synchronization.SynchronizationGuard;
import com.google.android.material.navigation.NavigationBarView;
import com.google.firebase.encoders.EncodingException;
import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.io.OutputStream;
import java.io.OutputStreamWriter;
import java.lang.reflect.Constructor;
import java.lang.reflect.InvocationTargetException;
import java.net.ConnectException;
import java.net.HttpURLConnection;
import java.net.URL;
import java.net.UnknownHostException;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Objects;
import java.util.Set;
import java.util.zip.GZIPInputStream;
import java.util.zip.GZIPOutputStream;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class o2 implements SharedElementCallback.OnSharedElementsReadyListener, rk1, HostCall, Function, i81, AccessibilityViewCommand, FragmentResultListener, NavigationBarView.OnItemSelectedListener, OnBackCompletedFallback, Predicate, zn1, SynchronizationGuard.CriticalSection, SupportSQLiteOpenHelper.Factory {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ o2(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // defpackage.rk1
    public Object a() {
        ScreenManager screenManager = (ScreenManager) this.b;
        h22.a();
        Screen top = screenManager.getTop();
        if (Log.isLoggable("CarApp", 3)) {
            Log.d("CarApp", "Requesting template from Screen " + top);
        }
        TemplateWrapper templateWrapper = top.getTemplateWrapper();
        ArrayList arrayList = new ArrayList();
        Iterator it = screenManager.a.iterator();
        while (it.hasNext()) {
            arrayList.add(((Screen) it.next()).getLastTemplateInfo());
        }
        templateWrapper.setTemplateInfosForScreenStack(arrayList);
        return templateWrapper;
    }

    @Override // androidx.core.util.Predicate
    public Predicate and(Predicate predicate) {
        Objects.requireNonNull(predicate);
        return new pc1(this, predicate, (byte) 1);
    }

    @Override // com.google.android.datatransport.runtime.retries.Function, defpackage.zn1
    public qk apply(Object obj) throws IOException {
        rk rkVar = (rk) this.b;
        pk pkVar = (pk) obj;
        Logging.i("CctTransportBackend", "Making request to: %s", pkVar.a);
        HttpURLConnection httpURLConnection = (HttpURLConnection) pkVar.a.openConnection();
        httpURLConnection.setConnectTimeout(30000);
        httpURLConnection.setReadTimeout(130000);
        httpURLConnection.setDoOutput(true);
        httpURLConnection.setInstanceFollowRedirects(false);
        httpURLConnection.setRequestMethod("POST");
        httpURLConnection.setRequestProperty("User-Agent", "datatransport/4.0.0 android/");
        httpURLConnection.setRequestProperty("Content-Encoding", "gzip");
        httpURLConnection.setRequestProperty("Content-Type", "application/json");
        httpURLConnection.setRequestProperty("Accept-Encoding", "gzip");
        String str = pkVar.c;
        if (str != null) {
            httpURLConnection.setRequestProperty("Cookie", "NID=".concat(str));
        }
        String str2 = pkVar.d;
        if (str2 != null) {
            httpURLConnection.setRequestProperty("X-Goog-Api-Key", str2);
        }
        try {
            OutputStream outputStream = httpURLConnection.getOutputStream();
            try {
                GZIPOutputStream gZIPOutputStream = new GZIPOutputStream(outputStream);
                try {
                    rkVar.a.g(pkVar.b, new BufferedWriter(new OutputStreamWriter(gZIPOutputStream)));
                    gZIPOutputStream.close();
                    if (outputStream != null) {
                        outputStream.close();
                    }
                    int responseCode = httpURLConnection.getResponseCode();
                    Logging.i("CctTransportBackend", "Status Code: %d", Integer.valueOf(responseCode));
                    Logging.d("CctTransportBackend", "Content-Type: %s", httpURLConnection.getHeaderField("Content-Type"));
                    Logging.d("CctTransportBackend", "Content-Encoding: %s", httpURLConnection.getHeaderField("Content-Encoding"));
                    if (responseCode == 302 || responseCode == 301 || responseCode == 307) {
                        return new qk(responseCode, new URL(httpURLConnection.getHeaderField("Location")), 0L);
                    }
                    if (responseCode != 200) {
                        return new qk(responseCode, null, 0L);
                    }
                    InputStream inputStream = httpURLConnection.getInputStream();
                    try {
                        InputStream gZIPInputStream = "gzip".equals(httpURLConnection.getHeaderField("Content-Encoding")) ? new GZIPInputStream(inputStream) : inputStream;
                        try {
                            qk qkVar = new qk(responseCode, null, LogResponse.fromJson(new BufferedReader(new InputStreamReader(gZIPInputStream))).getNextRequestWaitMillis());
                            if (gZIPInputStream != null) {
                                gZIPInputStream.close();
                            }
                            if (inputStream != null) {
                                inputStream.close();
                            }
                            return qkVar;
                        } catch (Throwable th) {
                            if (gZIPInputStream != null) {
                                try {
                                    gZIPInputStream.close();
                                } catch (Throwable th2) {
                                    th.addSuppressed(th2);
                                }
                            }
                            throw th;
                        }
                    } catch (Throwable th3) {
                        if (inputStream != null) {
                            try {
                                inputStream.close();
                            } catch (Throwable th4) {
                                th3.addSuppressed(th4);
                            }
                        }
                        throw th3;
                    }
                } catch (Throwable th5) {
                    try {
                        gZIPOutputStream.close();
                    } catch (Throwable th6) {
                        th5.addSuppressed(th6);
                    }
                    throw th5;
                }
            } catch (Throwable th7) {
                if (outputStream != null) {
                    try {
                        outputStream.close();
                    } catch (Throwable th8) {
                        th7.addSuppressed(th8);
                    }
                }
                throw th7;
            }
        } catch (EncodingException e) {
            e = e;
            Logging.e("CctTransportBackend", "Couldn't encode request, returning with 400", e);
            return new qk(400, null, 0L);
        } catch (ConnectException e2) {
            e = e2;
            Logging.e("CctTransportBackend", "Couldn't open connection, returning with 500", e);
            return new qk(500, null, 0L);
        } catch (UnknownHostException e3) {
            e = e3;
            Logging.e("CctTransportBackend", "Couldn't open connection, returning with 500", e);
            return new qk(500, null, 0L);
        } catch (IOException e4) {
            e = e4;
            Logging.e("CctTransportBackend", "Couldn't encode request, returning with 400", e);
            return new qk(400, null, 0L);
        }
    }

    @Override // com.google.android.datatransport.runtime.synchronization.SynchronizationGuard.CriticalSection
    public Object b() {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 16:
                return ((ClientHealthMetricsStore) obj).loadClientMetrics();
            case 17:
                ((Uploader) obj).i.resetClientMetrics();
                return null;
            case 18:
                return Integer.valueOf(((EventStore) obj).cleanUp());
            default:
                WorkInitializer workInitializer = (WorkInitializer) obj;
                Iterator it = workInitializer.b.loadActiveContexts().iterator();
                while (it.hasNext()) {
                    workInitializer.c.schedule((TransportContext) it.next(), 1);
                }
                return null;
        }
    }

    public boolean c(gv0 gv0Var, int i, Bundle bundle) {
        ks gv0Var2;
        AppCompatEditText appCompatEditText = (AppCompatEditText) this.b;
        int i2 = Build.VERSION.SDK_INT;
        if (i2 >= 25 && (i & 1) != 0) {
            try {
                ((gl0) gv0Var.b).f();
                Parcelable parcelable = (Parcelable) ((gl0) gv0Var.b).i();
                bundle = bundle == null ? new Bundle() : new Bundle(bundle);
                bundle.putParcelable("androidx.core.view.extra.INPUT_CONTENT_INFO", parcelable);
            } catch (Exception e) {
                Log.w("InputConnectionCompat", "Can't insert content from IME; requestPermission() failed", e);
                return false;
            }
        }
        gl0 gl0Var = (gl0) gv0Var.b;
        ClipData clipData = new ClipData(gl0Var.getDescription(), new ClipData.Item(gl0Var.e()));
        if (i2 >= 31) {
            gv0Var2 = new gv0(clipData, 2);
        } else {
            ls lsVar = new ls();
            lsVar.b = clipData;
            lsVar.c = 2;
            gv0Var2 = lsVar;
        }
        gv0Var2.h(gl0Var.b());
        gv0Var2.setExtras(bundle);
        return ViewCompat.performReceiveContent(appCompatEditText, gv0Var2.build()) == null;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper.Factory
    public SupportSQLiteOpenHelper create(SupportSQLiteOpenHelper.Configuration configuration) {
        Context context = (Context) this.b;
        configuration.getClass();
        SupportSQLiteOpenHelper.Configuration.Builder builder = SupportSQLiteOpenHelper.Configuration.Companion.builder(context);
        builder.name(configuration.name).callback(configuration.callback).noBackupDirectory(true).allowDataLossOnRecovery(true);
        return new FrameworkSQLiteOpenHelperFactory().create(builder.build());
    }

    @Override // androidx.car.app.HostCall
    public Object dispatch(Object obj) {
        byte b = this.a;
        Object obj2 = this.b;
        switch (b) {
            case 2:
                ((IAppHost) obj).sendLocation((Location) obj2);
                break;
            default:
                String str = CarContext.APP_SERVICE;
                ((ICarHost) obj).startCarApp((Intent) obj2);
                break;
        }
        return null;
    }

    @Override // defpackage.i81
    public Object g() {
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 5:
                Class cls = (Class) obj;
                try {
                    return j92.INSTANCE.a(cls);
                } catch (Exception e) {
                    throw new RuntimeException("Unable to create instance of " + cls + ". Registering an InstanceCreator or a TypeAdapter for this type, or adding a no-args constructor may fix this problem.", e);
                }
            default:
                Constructor constructor = (Constructor) obj;
                try {
                    return constructor.newInstance(null);
                } catch (IllegalAccessException e2) {
                    gw gwVar = xj1.a;
                    oc1.g("Unexpected IllegalAccessException occurred (Gson 2.13.1). Certain ReflectionAccessFilter features require Java >= 9 to work correctly. If you are not using ReflectionAccessFilter, report this to the Gson maintainers.", e2);
                    return null;
                } catch (InstantiationException e3) {
                    throw new RuntimeException("Failed to invoke constructor '" + xj1.b(constructor) + "' with no args", e3);
                } catch (InvocationTargetException e4) {
                    oc1.g("Failed to invoke constructor '" + xj1.b(constructor) + "' with no args", e4.getCause());
                    return null;
                }
        }
    }

    @Override // androidx.core.util.Predicate
    public Predicate negate() {
        return new o2(this, (byte) 13);
    }

    @Override // androidx.navigationevent.OnBackCompletedFallback
    public void onBackCompletedFallback() {
        Runnable runnable = ((OnBackPressedDispatcher) this.b).a;
        if (runnable != null) {
            runnable.run();
        }
    }

    @Override // androidx.fragment.app.FragmentResultListener
    public void onFragmentResult(String str, Bundle bundle) {
        ((Function2) this.b).invoke(str, bundle);
    }

    @Override // com.google.android.material.navigation.NavigationBarView.OnItemSelectedListener
    public boolean onNavigationItemSelected(MenuItem menuItem) {
        NavController navController = (NavController) this.b;
        NavigationUI navigationUI = NavigationUI.INSTANCE;
        menuItem.getClass();
        return NavigationUI.onNavDestinationSelected(menuItem, navController);
    }

    @Override // androidx.core.app.SharedElementCallback.OnSharedElementsReadyListener
    public void onSharedElementsReady() {
        ((android.app.SharedElementCallback.OnSharedElementsReadyListener) this.b).onSharedElementsReady();
    }

    @Override // androidx.core.util.Predicate
    public Predicate or(Predicate predicate) {
        Objects.requireNonNull(predicate);
        return new pc1(this, predicate, (byte) 0);
    }

    @Override // androidx.core.view.accessibility.AccessibilityViewCommand
    public boolean perform(View view, AccessibilityViewCommand.CommandArguments commandArguments) {
        DrawerLayout drawerLayout = (DrawerLayout) this.b;
        int i = DrawerLayout.STATE_IDLE;
        if (!drawerLayout.isDrawerOpen(view) || drawerLayout.getDrawerLockMode(view) == 2) {
            return false;
        }
        drawerLayout.closeDrawer(view);
        return true;
    }

    @Override // androidx.core.util.Predicate
    public boolean test(Object obj) {
        return !((Predicate) this.b).test(obj);
    }

    @Override // defpackage.zn1
    public Object apply(Object obj) {
        HashMap map = (HashMap) this.b;
        Cursor cursor = (Cursor) obj;
        Encoding encoding = SQLiteEventStore.f;
        while (cursor.moveToNext()) {
            long j = cursor.getLong(0);
            Set hashSet = (Set) map.get(Long.valueOf(j));
            if (hashSet == null) {
                hashSet = new HashSet();
                map.put(Long.valueOf(j), hashSet);
            }
            hashSet.add(new ao1(cursor.getString(1), cursor.getString(2)));
        }
        return null;
    }
}
