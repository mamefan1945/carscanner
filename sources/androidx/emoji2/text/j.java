package androidx.emoji2.text;

import android.content.Context;
import android.content.pm.PackageManager;
import android.net.Uri;
import android.os.Handler;
import defpackage.ac0;
import defpackage.b2;
import defpackage.bc0;
import defpackage.gw;
import defpackage.mq;
import defpackage.nc1;
import defpackage.ob0;
import defpackage.oc1;
import defpackage.pb0;
import defpackage.qb0;
import defpackage.t31;
import java.util.concurrent.Executor;
import java.util.concurrent.LinkedBlockingDeque;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j implements EmojiCompat.MetadataRepoLoader {
    public final Context a;
    public final ob0 b;
    public final FontRequestEmojiCompatConfig.FontProviderHelper c;
    public final Object d = new Object();
    public Handler e;
    public Executor f;
    public ThreadPoolExecutor g;
    public FontRequestEmojiCompatConfig.RetryPolicy h;
    public EmojiCompat.MetadataRepoLoaderCallback i;
    public qb0 j;
    public pb0 k;

    public j(Context context, ob0 ob0Var, FontRequestEmojiCompatConfig.FontProviderHelper fontProviderHelper) {
        nc1.f(context, "Context cannot be null");
        nc1.f(ob0Var, "FontRequest cannot be null");
        this.a = context.getApplicationContext();
        this.b = ob0Var;
        this.c = fontProviderHelper;
    }

    @Override // androidx.emoji2.text.EmojiCompat.MetadataRepoLoader
    public final void a(EmojiCompat.MetadataRepoLoaderCallback metadataRepoLoaderCallback) {
        synchronized (this.d) {
            this.i = metadataRepoLoaderCallback;
        }
        c();
    }

    public final void b() {
        synchronized (this.d) {
            try {
                this.i = null;
                qb0 qb0Var = this.j;
                if (qb0Var != null) {
                    this.c.unregisterObserver(this.a, qb0Var);
                    this.j = null;
                }
                Handler handler = this.e;
                if (handler != null) {
                    handler.removeCallbacks(this.k);
                }
                this.e = null;
                ThreadPoolExecutor threadPoolExecutor = this.g;
                if (threadPoolExecutor != null) {
                    threadPoolExecutor.shutdown();
                }
                this.f = null;
                this.g = null;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void c() {
        synchronized (this.d) {
            try {
                if (this.i == null) {
                    return;
                }
                Executor executor = this.f;
                if (executor == null) {
                    ThreadPoolExecutor threadPoolExecutor = new ThreadPoolExecutor(0, 1, 15L, TimeUnit.SECONDS, new LinkedBlockingDeque(), new mq("emojiCompat"));
                    threadPoolExecutor.allowCoreThreadTimeOut(true);
                    this.g = threadPoolExecutor;
                    this.f = threadPoolExecutor;
                    executor = threadPoolExecutor;
                }
                executor.execute(new pb0(this, (byte) 0));
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final bc0 d() {
        try {
            ac0 ac0VarFetchFonts = this.c.fetchFonts(this.a, this.b);
            if (ac0VarFetchFonts.a) {
                t31.b(b2.r(new StringBuilder("fetchFonts failed ("), ")", ac0VarFetchFonts.a ? 1 : 0));
                return null;
            }
            bc0[] bc0VarArr = (bc0[]) ac0VarFetchFonts.b.get(0);
            if (bc0VarArr != null && bc0VarArr.length != 0) {
                return bc0VarArr[0];
            }
            t31.b("fetchFonts failed (empty result)");
            return null;
        } catch (PackageManager.NameNotFoundException e) {
            oc1.g("provider not found", e);
            return null;
        }
    }

    public final void e(Uri uri, long j) {
        synchronized (this.d) {
            try {
                Handler handlerP = this.e;
                if (handlerP == null) {
                    handlerP = gw.p();
                    this.e = handlerP;
                }
                if (this.j == null) {
                    qb0 qb0Var = new qb0(this, handlerP);
                    this.j = qb0Var;
                    this.c.registerObserver(this.a, uri, qb0Var);
                }
                pb0 pb0Var = this.k;
                if (pb0Var == null) {
                    pb0Var = new pb0(this, (byte) 1);
                    this.k = pb0Var;
                }
                handlerP.postDelayed(pb0Var, j);
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
