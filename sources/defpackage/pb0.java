package defpackage;

import android.graphics.Typeface;
import android.os.Trace;
import androidx.emoji2.text.EmojiCompat;
import androidx.emoji2.text.FontRequestEmojiCompatConfig;
import androidx.emoji2.text.MetadataRepo;
import androidx.emoji2.text.j;
import java.lang.reflect.Method;
import java.nio.MappedByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class pb0 implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ j b;

    public /* synthetic */ pb0(j jVar, byte b) {
        this.a = b;
        this.b = jVar;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        j jVar = this.b;
        switch (b) {
            case 0:
                synchronized (jVar.d) {
                    try {
                        if (jVar.i == null) {
                            return;
                        }
                        try {
                            bc0 bc0VarD = jVar.d();
                            int i = bc0VarD.f;
                            if (i == 2) {
                                synchronized (jVar.d) {
                                    try {
                                        FontRequestEmojiCompatConfig.RetryPolicy retryPolicy = jVar.h;
                                        if (retryPolicy != null) {
                                            long retryDelay = retryPolicy.getRetryDelay();
                                            if (retryDelay >= 0) {
                                                jVar.e(bc0VarD.a, retryDelay);
                                                return;
                                            }
                                        }
                                    } catch (Throwable th) {
                                        throw th;
                                    }
                                }
                            }
                            if (i != 0) {
                                throw new RuntimeException("fetchFonts result is not OK. (" + i + ")");
                            }
                            try {
                                Method method = c42.b;
                                Trace.beginSection("EmojiCompat.FontRequestEmojiCompatConfig.buildTypeface");
                                Typeface typefaceBuildTypeface = jVar.c.buildTypeface(jVar.a, bc0VarD);
                                MappedByteBuffer mappedByteBufferD = o72.d(jVar.a, bc0VarD.a);
                                if (mappedByteBufferD == null || typefaceBuildTypeface == null) {
                                    throw new RuntimeException("Unable to open file.");
                                }
                                MetadataRepo metadataRepoCreate = MetadataRepo.create(typefaceBuildTypeface, mappedByteBufferD);
                                Trace.endSection();
                                synchronized (jVar.d) {
                                    try {
                                        EmojiCompat.MetadataRepoLoaderCallback metadataRepoLoaderCallback = jVar.i;
                                        if (metadataRepoLoaderCallback != null) {
                                            metadataRepoLoaderCallback.onLoaded(metadataRepoCreate);
                                        }
                                    } catch (Throwable th2) {
                                        throw th2;
                                    }
                                    break;
                                }
                                jVar.b();
                                return;
                            } catch (Throwable th3) {
                                Method method2 = c42.b;
                                Trace.endSection();
                                throw th3;
                            }
                        } catch (Throwable th4) {
                            synchronized (jVar.d) {
                                try {
                                    EmojiCompat.MetadataRepoLoaderCallback metadataRepoLoaderCallback2 = jVar.i;
                                    if (metadataRepoLoaderCallback2 != null) {
                                        metadataRepoLoaderCallback2.onFailed(th4);
                                    }
                                    jVar.b();
                                    return;
                                } catch (Throwable th5) {
                                    throw th5;
                                }
                            }
                        }
                    } catch (Throwable th6) {
                        throw th6;
                    }
                }
            default:
                jVar.c();
                return;
        }
    }
}
