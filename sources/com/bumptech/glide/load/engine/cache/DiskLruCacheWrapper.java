package com.bumptech.glide.load.engine.cache;

import android.util.Log;
import com.bumptech.glide.disklrucache.DiskLruCache;
import com.bumptech.glide.load.Key;
import defpackage.g9;
import defpackage.jz;
import defpackage.kz;
import java.io.File;
import java.io.IOException;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DiskLruCacheWrapper implements DiskCache {
    public static DiskLruCacheWrapper f;
    public final File b;
    public final long c;
    public DiskLruCache e;
    public final g9 d = new g9((byte) 5);
    public final SafeKeyGenerator a = new SafeKeyGenerator();

    @Deprecated
    public DiskLruCacheWrapper(File file, long j) {
        this.b = file;
        this.c = j;
    }

    public static DiskCache create(File file, long j) {
        return new DiskLruCacheWrapper(file, j);
    }

    public final synchronized DiskLruCache a() {
        DiskLruCache diskLruCacheOpen;
        diskLruCacheOpen = this.e;
        if (diskLruCacheOpen == null) {
            diskLruCacheOpen = DiskLruCache.open(this.b, 1, 1, this.c);
            this.e = diskLruCacheOpen;
        }
        return diskLruCacheOpen;
    }

    public final synchronized void b() {
        this.e = null;
    }

    @Override // com.bumptech.glide.load.engine.cache.DiskCache
    public synchronized void clear() {
        try {
            try {
                a().delete();
            } catch (IOException e) {
                if (Log.isLoggable("DiskLruCacheWrapper", 5)) {
                    Log.w("DiskLruCacheWrapper", "Unable to clear disk cache or disk cache cleared externally", e);
                }
            }
            b();
        } catch (Throwable th) {
            b();
            throw th;
        }
    }

    public void delete(Key key) {
        try {
            a().remove(this.a.getSafeKey(key));
        } catch (IOException e) {
            if (Log.isLoggable("DiskLruCacheWrapper", 5)) {
                Log.w("DiskLruCacheWrapper", "Unable to delete from disk cache", e);
            }
        }
    }

    @Override // com.bumptech.glide.load.engine.cache.DiskCache
    public File get(Key key) {
        String safeKey = this.a.getSafeKey(key);
        if (Log.isLoggable("DiskLruCacheWrapper", 2)) {
            Log.v("DiskLruCacheWrapper", "Get: Obtained: " + safeKey + " for for Key: " + key);
        }
        try {
            DiskLruCache.Value value = a().get(safeKey);
            if (value != null) {
                return value.getFile(0);
            }
            return null;
        } catch (IOException e) {
            if (!Log.isLoggable("DiskLruCacheWrapper", 5)) {
                return null;
            }
            Log.w("DiskLruCacheWrapper", "Unable to get from disk cache", e);
            return null;
        }
    }

    @Override // com.bumptech.glide.load.engine.cache.DiskCache
    public void put(Key key, DiskCache.Writer writer) {
        jz jzVarB;
        String safeKey = this.a.getSafeKey(key);
        g9 g9Var = this.d;
        synchronized (g9Var) {
            try {
                jzVarB = (jz) ((HashMap) g9Var.b).get(safeKey);
                if (jzVarB == null) {
                    jzVarB = ((kz) g9Var.c).b();
                    ((HashMap) g9Var.b).put(safeKey, jzVarB);
                }
                jzVarB.b++;
            } catch (Throwable th) {
                throw th;
            }
        }
        jzVarB.a.lock();
        try {
            if (Log.isLoggable("DiskLruCacheWrapper", 2)) {
                Log.v("DiskLruCacheWrapper", "Put: Obtained: " + safeKey + " for for Key: " + key);
            }
            try {
                DiskLruCache diskLruCacheA = a();
                if (diskLruCacheA.get(safeKey) == null) {
                    DiskLruCache.Editor editorEdit = diskLruCacheA.edit(safeKey);
                    if (editorEdit == null) {
                        throw new IllegalStateException("Had two simultaneous puts for: " + safeKey);
                    }
                    try {
                        if (writer.a(editorEdit.getFile(0))) {
                            editorEdit.commit();
                        }
                        editorEdit.abortUnlessCommitted();
                    } catch (Throwable th2) {
                        editorEdit.abortUnlessCommitted();
                        throw th2;
                    }
                }
            } catch (IOException e) {
                if (Log.isLoggable("DiskLruCacheWrapper", 5)) {
                    Log.w("DiskLruCacheWrapper", "Unable to put to disk cache", e);
                }
            }
            this.d.z(safeKey);
        } catch (Throwable th3) {
            this.d.z(safeKey);
            throw th3;
        }
    }

    @Deprecated
    public static synchronized DiskCache get(File file, long j) {
        DiskLruCacheWrapper diskLruCacheWrapper;
        diskLruCacheWrapper = f;
        if (diskLruCacheWrapper == null) {
            diskLruCacheWrapper = new DiskLruCacheWrapper(file, j);
            f = diskLruCacheWrapper;
        }
        return diskLruCacheWrapper;
    }
}
