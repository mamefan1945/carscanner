package com.google.android.gms.common.api;

import android.app.Activity;
import android.content.Context;
import android.os.Build;
import android.os.Looper;
import androidx.core.content.ContextCompat;
import com.google.android.gms.common.api.internal.ApiKey;
import com.google.android.gms.common.api.internal.BaseImplementation;
import com.google.android.gms.common.api.internal.GoogleApiManager;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.RegisterListenerMethod;
import com.google.android.gms.common.api.internal.RegistrationMethods;
import com.google.android.gms.common.api.internal.StatusExceptionMapper;
import com.google.android.gms.common.api.internal.TaskApiCall;
import com.google.android.gms.common.api.internal.UnregisterListenerMethod;
import com.google.android.gms.common.api.internal.a;
import com.google.android.gms.common.api.internal.b;
import com.google.android.gms.common.api.internal.zaab;
import com.google.android.gms.common.api.internal.zabk;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import defpackage.d40;
import defpackage.d72;
import defpackage.e03;
import defpackage.gv0;
import defpackage.jb;
import defpackage.jg0;
import defpackage.kv1;
import defpackage.ne;
import defpackage.o7;
import defpackage.vn;
import defpackage.xq2;
import java.util.Collections;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class GoogleApi<O extends o7> implements HasApiKey<O> {
    public final Context a;
    public final String b;
    public final gv0 c;
    public final Api d;
    public final o7 e;
    public final ApiKey f;
    public final Looper g;
    public final int h;
    public final b i;
    public final StatusExceptionMapper j;
    protected final GoogleApiManager zaa;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Settings {
        public static final Settings DEFAULT_SETTINGS = new Settings(new jg0(), Looper.getMainLooper());
        public final StatusExceptionMapper zaa;
        public final Looper zab;

        public Settings(StatusExceptionMapper statusExceptionMapper, Looper looper) {
            this.zaa = statusExceptionMapper;
            this.zab = looper;
        }
    }

    private GoogleApi(Context context, Activity activity, Api api, o7 o7Var, Settings settings) {
        e03.h(context, "Null context is not permitted.");
        e03.h(api, "Api must not be null.");
        e03.h(settings, "Settings must not be null; use Settings.DEFAULT_SETTINGS instead.");
        Context applicationContext = context.getApplicationContext();
        e03.h(applicationContext, "The provided context did not have an application context.");
        this.a = applicationContext;
        int i = Build.VERSION.SDK_INT;
        String attributionTag = i >= 30 ? ContextCompat.getAttributionTag(context) : getApiFallbackAttributionTag(context);
        this.b = attributionTag;
        this.c = i >= 31 ? new gv0((Object) context.getAttributionSource(), (byte) 8) : null;
        this.d = api;
        this.e = o7Var;
        this.g = settings.zab;
        ApiKey sharedApiKey = ApiKey.getSharedApiKey(api, o7Var, attributionTag);
        this.f = sharedApiKey;
        this.i = new b(this);
        GoogleApiManager googleApiManagerZaa = GoogleApiManager.zaa(applicationContext);
        this.zaa = googleApiManagerZaa;
        this.h = googleApiManagerZaa.zac();
        this.j = settings.zaa;
        if (activity != null && !(activity instanceof GoogleApiActivity) && Looper.myLooper() == Looper.getMainLooper()) {
            zaab.zaa(activity, googleApiManagerZaa, sharedApiKey);
        }
        googleApiManagerZaa.zad(this);
    }

    public final vn a() {
        vn vnVar = new vn((byte) 0);
        Set set = Collections.EMPTY_SET;
        jb jbVar = (jb) vnVar.d;
        if (jbVar == null) {
            jbVar = new jb(0);
            vnVar.d = jbVar;
        }
        jbVar.addAll(set);
        Context context = this.a;
        vnVar.c = context.getClass().getName();
        vnVar.b = context.getPackageName();
        return vnVar;
    }

    public GoogleApiClient asGoogleApiClient() {
        return this.i;
    }

    public Task<Boolean> disconnectService() {
        return this.zaa.zaj(this);
    }

    public <TResult, A extends Api.AnyClient> Task<TResult> doBestEffortWrite(TaskApiCall<A, TResult> taskApiCall) {
        TaskCompletionSource taskCompletionSource = new TaskCompletionSource();
        this.zaa.zal(this, 2, taskApiCall, taskCompletionSource, this.j);
        return taskCompletionSource.getTask();
    }

    public <TResult, A extends Api.AnyClient> Task<TResult> doRead(TaskApiCall<A, TResult> taskApiCall) {
        TaskCompletionSource taskCompletionSource = new TaskCompletionSource();
        this.zaa.zal(this, 0, taskApiCall, taskCompletionSource, this.j);
        return taskCompletionSource.getTask();
    }

    @Deprecated
    public <A extends Api.AnyClient, T extends RegisterListenerMethod<A, ?>, U extends UnregisterListenerMethod<A, ?>> Task<Void> doRegisterEventListener(T t, U u) {
        e03.g(t);
        e03.g(u);
        e03.h(t.getListenerKey(), "Listener has already been released.");
        e03.h(u.getListenerKey(), "Listener has already been released.");
        e03.b(d72.i(t.getListenerKey(), u.getListenerKey()), "Listener registration and unregistration methods must be constructed with the same ListenerHolder.");
        return this.zaa.zan(this, t, u, d40.b);
    }

    public Task<Boolean> doUnregisterEventListener(ListenerHolder.ListenerKey<?> listenerKey, int i) {
        e03.h(listenerKey, "Listener key cannot be null.");
        return this.zaa.zao(this, listenerKey, i);
    }

    public <TResult, A extends Api.AnyClient> Task<TResult> doWrite(TaskApiCall<A, TResult> taskApiCall) {
        TaskCompletionSource taskCompletionSource = new TaskCompletionSource();
        this.zaa.zal(this, 1, taskApiCall, taskCompletionSource, this.j);
        return taskCompletionSource.getTask();
    }

    public String getApiFallbackAttributionTag(Context context) {
        return null;
    }

    @Override // com.google.android.gms.common.api.HasApiKey
    public final ApiKey<O> getApiKey() {
        return this.f;
    }

    public O getApiOptions() {
        return (O) this.e;
    }

    public Context getApplicationContext() {
        return this.a;
    }

    public String getContextAttributionTag() {
        return this.b;
    }

    @Deprecated
    public String getContextFeatureId() {
        return this.b;
    }

    public Looper getLooper() {
        return this.g;
    }

    public <L> ListenerHolder<L> registerListener(L l, String str) {
        return a.a(this.g, l, str);
    }

    public final int zab() {
        return this.h;
    }

    /* JADX WARN: Multi-variable type inference failed */
    public final Api.Client zaf(Looper looper, zabk zabkVar) {
        vn vnVarA = a();
        xq2 xq2Var = new xq2((jb) vnVarA.d, (String) vnVarA.b, (String) vnVarA.c, (kv1) vnVarA.e);
        Api.AbstractClientBuilder abstractClientBuilderZab = this.d.zab();
        e03.g(abstractClientBuilderZab);
        Api.Client clientA = abstractClientBuilderZab.a(this.a, looper, xq2Var, this.e, zabkVar, zabkVar);
        gv0 gv0Var = this.c;
        if (gv0Var != null && (clientA instanceof ne)) {
            ((ne) clientA).w = gv0Var;
            return clientA;
        }
        String contextAttributionTag = getContextAttributionTag();
        if (contextAttributionTag != null && (clientA instanceof ne)) {
            ((ne) clientA).v = contextAttributionTag;
        }
        return clientA;
    }

    public Task<Boolean> doUnregisterEventListener(ListenerHolder.ListenerKey<?> listenerKey) {
        return doUnregisterEventListener(listenerKey, 0);
    }

    public <A extends Api.AnyClient, T extends BaseImplementation.ApiMethodImpl<? extends Result, A>> T doBestEffortWrite(T t) {
        t.zak();
        this.zaa.zak(this, 2, t);
        return t;
    }

    public <A extends Api.AnyClient, T extends BaseImplementation.ApiMethodImpl<? extends Result, A>> T doRead(T t) {
        t.zak();
        this.zaa.zak(this, 0, t);
        return t;
    }

    public <A extends Api.AnyClient, T extends BaseImplementation.ApiMethodImpl<? extends Result, A>> T doWrite(T t) {
        t.zak();
        this.zaa.zak(this, 1, t);
        return t;
    }

    public <A extends Api.AnyClient> Task<Void> doRegisterEventListener(RegistrationMethods<A, ?> registrationMethods) {
        e03.g(registrationMethods);
        e03.h(registrationMethods.register.getListenerKey(), "Listener has already been released.");
        UnregisterListenerMethod unregisterListenerMethod = registrationMethods.zaa;
        e03.h(unregisterListenerMethod.getListenerKey(), "Listener has already been released.");
        return this.zaa.zan(this, registrationMethods.register, unregisterListenerMethod, registrationMethods.zab);
    }

    /* JADX WARN: Illegal instructions before constructor call */
    @Deprecated
    public GoogleApi(Activity activity, Api<O> api, O o, StatusExceptionMapper statusExceptionMapper) {
        e03.h(statusExceptionMapper, "StatusExceptionMapper must not be null.");
        Looper mainLooper = activity.getMainLooper();
        e03.h(mainLooper, "Looper must not be null.");
        this(activity, (Api) api, (o7) o, new Settings(statusExceptionMapper, mainLooper));
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    @Deprecated
    public GoogleApi(Context context, Api<O> api, O o, StatusExceptionMapper statusExceptionMapper) {
        this(context, api, o, new Settings(statusExceptionMapper, Looper.getMainLooper()));
        e03.h(statusExceptionMapper, "StatusExceptionMapper must not be null.");
    }

    public GoogleApi(Activity activity, Api<O> api, O o, Settings settings) {
        this(activity, activity, api, o, settings);
    }

    public GoogleApi(Context context, Api<O> api, O o, Settings settings) {
        this(context, null, api, o, settings);
    }
}
