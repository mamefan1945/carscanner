package com.bumptech.glide.disklrucache;

import android.os.Build;
import android.os.StrictMode;
import defpackage.ba2;
import defpackage.gi0;
import defpackage.jj1;
import defpackage.lz;
import defpackage.mz;
import defpackage.qy1;
import defpackage.v20;
import java.io.BufferedWriter;
import java.io.Closeable;
import java.io.EOFException;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStreamReader;
import java.io.OutputStreamWriter;
import java.io.StringWriter;
import java.nio.charset.Charset;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.concurrent.LinkedBlockingQueue;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class DiskLruCache implements Closeable {
    public final File a;
    public final File b;
    public final File c;
    public final File d;
    public final int e;
    public long f;
    public final int g;
    public BufferedWriter i;
    public int k;
    public long h = 0;
    public final LinkedHashMap j = new LinkedHashMap(0, 0.75f, true);
    public long l = 0;
    public final ThreadPoolExecutor m = new ThreadPoolExecutor(0, 1, 60, TimeUnit.SECONDS, new LinkedBlockingQueue(), new mz());
    public final lz n = new lz(this);

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public final class Editor {
        public final a a;
        public final boolean[] b;
        public boolean c;

        public Editor(a aVar) {
            this.a = aVar;
            this.b = aVar.e ? null : new boolean[DiskLruCache.this.g];
        }

        public void abort() {
            DiskLruCache.this.i(this, false);
        }

        public void abortUnlessCommitted() {
            if (this.c) {
                return;
            }
            try {
                abort();
            } catch (IOException unused) {
            }
        }

        public void commit() {
            DiskLruCache.this.i(this, true);
            this.c = true;
        }

        public File getFile(int i) {
            File file;
            synchronized (DiskLruCache.this) {
                try {
                    a aVar = this.a;
                    if (aVar.f != this) {
                        throw new IllegalStateException();
                    }
                    if (!aVar.e) {
                        this.b[i] = true;
                    }
                    file = aVar.d[i];
                    DiskLruCache.this.a.mkdirs();
                } catch (Throwable th) {
                    throw th;
                }
            }
            return file;
        }

        public String getString(int i) {
            FileInputStream fileInputStream;
            synchronized (DiskLruCache.this) {
                a aVar = this.a;
                if (aVar.f != this) {
                    throw new IllegalStateException();
                }
                if (aVar.e) {
                    try {
                        fileInputStream = new FileInputStream(this.a.c[i]);
                    } catch (FileNotFoundException unused) {
                        fileInputStream = null;
                    }
                }
                fileInputStream = null;
            }
            if (fileInputStream != null) {
                return DiskLruCache.q(fileInputStream);
            }
            return null;
        }

        public void set(int i, String str) throws Throwable {
            OutputStreamWriter outputStreamWriter = null;
            try {
                OutputStreamWriter outputStreamWriter2 = new OutputStreamWriter(new FileOutputStream(getFile(i)), ba2.b);
                try {
                    outputStreamWriter2.write(str);
                    try {
                        outputStreamWriter2.close();
                    } catch (RuntimeException e) {
                        throw e;
                    } catch (Exception unused) {
                    }
                } catch (Throwable th) {
                    th = th;
                    outputStreamWriter = outputStreamWriter2;
                    Charset charset = ba2.a;
                    if (outputStreamWriter != null) {
                        try {
                            outputStreamWriter.close();
                        } catch (RuntimeException e2) {
                            throw e2;
                        } catch (Exception unused2) {
                        }
                    }
                    throw th;
                }
            } catch (Throwable th2) {
                th = th2;
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public final class Value {
        public final String a;
        public final long b;
        public final long[] c;
        public final File[] d;

        public Value(String str, long j, File[] fileArr, long[] jArr) {
            this.a = str;
            this.b = j;
            this.d = fileArr;
            this.c = jArr;
        }

        public Editor edit() {
            return DiskLruCache.this.edit(this.a, this.b);
        }

        public File getFile(int i) {
            return this.d[i];
        }

        public long getLength(int i) {
            return this.c[i];
        }

        public String getString(int i) {
            return DiskLruCache.q(new FileInputStream(this.d[i]));
        }
    }

    public DiskLruCache(File file, int i, int i2, long j) {
        this.a = file;
        this.e = i;
        this.b = new File(file, "journal");
        this.c = new File(file, "journal.tmp");
        this.d = new File(file, "journal.bkp");
        this.g = i2;
        this.f = j;
    }

    public static void J(File file, File file2, boolean z) throws IOException {
        if (z) {
            l(file2);
        }
        if (!file.renameTo(file2)) {
            throw new IOException();
        }
    }

    public static void c(BufferedWriter bufferedWriter) throws IOException {
        if (Build.VERSION.SDK_INT < 26) {
            bufferedWriter.close();
            return;
        }
        StrictMode.ThreadPolicy threadPolicy = StrictMode.getThreadPolicy();
        StrictMode.setThreadPolicy(new StrictMode.ThreadPolicy.Builder(threadPolicy).permitUnbufferedIo().build());
        try {
            bufferedWriter.close();
        } finally {
            StrictMode.setThreadPolicy(threadPolicy);
        }
    }

    /* JADX INFO: Access modifiers changed from: private */
    public synchronized Editor edit(String str, long j) {
        if (this.i == null) {
            throw new IllegalStateException("cache is closed");
        }
        a aVar = (a) this.j.get(str);
        if (j != -1 && (aVar == null || aVar.g != j)) {
            return null;
        }
        if (aVar == null) {
            aVar = new a(this, str);
            this.j.put(str, aVar);
        } else if (aVar.f != null) {
            return null;
        }
        Editor editor = new Editor(aVar);
        aVar.f = editor;
        this.i.append((CharSequence) "DIRTY");
        this.i.append(' ');
        this.i.append((CharSequence) str);
        this.i.append('\n');
        m(this.i);
        return editor;
    }

    public static void l(File file) throws IOException {
        if (file.exists() && !file.delete()) {
            throw new IOException();
        }
    }

    public static void m(BufferedWriter bufferedWriter) throws IOException {
        if (Build.VERSION.SDK_INT < 26) {
            bufferedWriter.flush();
            return;
        }
        StrictMode.ThreadPolicy threadPolicy = StrictMode.getThreadPolicy();
        StrictMode.setThreadPolicy(new StrictMode.ThreadPolicy.Builder(threadPolicy).permitUnbufferedIo().build());
        try {
            bufferedWriter.flush();
        } finally {
            StrictMode.setThreadPolicy(threadPolicy);
        }
    }

    public static DiskLruCache open(File file, int i, int i2, long j) throws IOException {
        if (j <= 0) {
            jj1.h("maxSize <= 0");
            return null;
        }
        if (i2 <= 0) {
            jj1.h("valueCount <= 0");
            return null;
        }
        File file2 = new File(file, "journal.bkp");
        if (file2.exists()) {
            File file3 = new File(file, "journal");
            if (file3.exists()) {
                file2.delete();
            } else {
                J(file2, file3, false);
            }
        }
        DiskLruCache diskLruCache = new DiskLruCache(file, i, i2, j);
        if (diskLruCache.b.exists()) {
            try {
                diskLruCache.G();
                diskLruCache.F();
                return diskLruCache;
            } catch (IOException e) {
                System.out.println("DiskLruCache " + file + " is corrupt: " + e.getMessage() + ", removing");
                diskLruCache.delete();
            }
        }
        file.mkdirs();
        DiskLruCache diskLruCache2 = new DiskLruCache(file, i, i2, j);
        diskLruCache2.I();
        return diskLruCache2;
    }

    public static String q(FileInputStream fileInputStream) throws IOException {
        InputStreamReader inputStreamReader = new InputStreamReader(fileInputStream, ba2.b);
        try {
            StringWriter stringWriter = new StringWriter();
            char[] cArr = new char[1024];
            while (true) {
                int i = inputStreamReader.read(cArr);
                if (i == -1) {
                    return stringWriter.toString();
                }
                stringWriter.write(cArr, 0, i);
            }
        } finally {
            inputStreamReader.close();
        }
    }

    public final void F() throws IOException {
        l(this.c);
        Iterator it = this.j.values().iterator();
        while (it.hasNext()) {
            a aVar = (a) it.next();
            Editor editor = aVar.f;
            int i = this.g;
            int i2 = 0;
            if (editor == null) {
                while (i2 < i) {
                    this.h += aVar.b[i2];
                    i2++;
                }
            } else {
                aVar.f = null;
                while (i2 < i) {
                    l(aVar.c[i2]);
                    l(aVar.d[i2]);
                    i2++;
                }
                it.remove();
            }
        }
    }

    public final void G() {
        File file = this.b;
        qy1 qy1Var = new qy1(new FileInputStream(file), ba2.a);
        try {
            String strA = qy1Var.a();
            String strA2 = qy1Var.a();
            String strA3 = qy1Var.a();
            String strA4 = qy1Var.a();
            String strA5 = qy1Var.a();
            if (!"libcore.io.DiskLruCache".equals(strA) || !"1".equals(strA2) || !Integer.toString(this.e).equals(strA3) || !Integer.toString(this.g).equals(strA4) || !"".equals(strA5)) {
                throw new IOException("unexpected journal header: [" + strA + ", " + strA2 + ", " + strA4 + ", " + strA5 + "]");
            }
            int i = 0;
            while (true) {
                try {
                    H(qy1Var.a());
                    i++;
                } catch (EOFException unused) {
                    this.k = i - this.j.size();
                    if (qy1Var.e == -1) {
                        I();
                    } else {
                        this.i = new BufferedWriter(new OutputStreamWriter(new FileOutputStream(file, true), ba2.a));
                    }
                    try {
                        qy1Var.close();
                        return;
                    } catch (RuntimeException e) {
                        throw e;
                    } catch (Exception unused2) {
                        return;
                    }
                }
            }
        } catch (Throwable th) {
            try {
                qy1Var.close();
            } catch (RuntimeException e2) {
                throw e2;
            } catch (Exception unused3) {
            }
            throw th;
        }
    }

    public final void H(String str) throws IOException {
        String strSubstring;
        int iIndexOf = str.indexOf(32);
        if (iIndexOf == -1) {
            gi0.l("unexpected journal line: ".concat(str));
            return;
        }
        int i = iIndexOf + 1;
        int iIndexOf2 = str.indexOf(32, i);
        LinkedHashMap linkedHashMap = this.j;
        if (iIndexOf2 == -1) {
            strSubstring = str.substring(i);
            if (iIndexOf == 6 && str.startsWith("REMOVE")) {
                linkedHashMap.remove(strSubstring);
                return;
            }
        } else {
            strSubstring = str.substring(i, iIndexOf2);
        }
        a aVar = (a) linkedHashMap.get(strSubstring);
        if (aVar == null) {
            aVar = new a(this, strSubstring);
            linkedHashMap.put(strSubstring, aVar);
        }
        if (iIndexOf2 == -1 || iIndexOf != 5 || !str.startsWith("CLEAN")) {
            if (iIndexOf2 == -1 && iIndexOf == 5 && str.startsWith("DIRTY")) {
                aVar.f = new Editor(aVar);
                return;
            } else {
                if (iIndexOf2 == -1 && iIndexOf == 4 && str.startsWith("READ")) {
                    return;
                }
                gi0.l("unexpected journal line: ".concat(str));
                return;
            }
        }
        String[] strArrSplit = str.substring(iIndexOf2 + 1).split(" ");
        aVar.e = true;
        aVar.f = null;
        if (strArrSplit.length != aVar.h.g) {
            v20.g(Arrays.toString(strArrSplit), "unexpected journal line: ");
            return;
        }
        for (int i2 = 0; i2 < strArrSplit.length; i2++) {
            try {
                aVar.b[i2] = Long.parseLong(strArrSplit[i2]);
            } catch (NumberFormatException unused) {
                v20.g(Arrays.toString(strArrSplit), "unexpected journal line: ");
                return;
            }
        }
    }

    public final synchronized void I() {
        try {
            BufferedWriter bufferedWriter = this.i;
            if (bufferedWriter != null) {
                c(bufferedWriter);
            }
            BufferedWriter bufferedWriter2 = new BufferedWriter(new OutputStreamWriter(new FileOutputStream(this.c), ba2.a));
            try {
                bufferedWriter2.write("libcore.io.DiskLruCache");
                bufferedWriter2.write("\n");
                bufferedWriter2.write("1");
                bufferedWriter2.write("\n");
                bufferedWriter2.write(Integer.toString(this.e));
                bufferedWriter2.write("\n");
                bufferedWriter2.write(Integer.toString(this.g));
                bufferedWriter2.write("\n");
                bufferedWriter2.write("\n");
                for (a aVar : this.j.values()) {
                    if (aVar.f != null) {
                        bufferedWriter2.write("DIRTY " + aVar.a + '\n');
                    } else {
                        bufferedWriter2.write("CLEAN " + aVar.a + aVar.a() + '\n');
                    }
                }
                c(bufferedWriter2);
                if (this.b.exists()) {
                    J(this.b, this.d, true);
                }
                J(this.c, this.b, false);
                this.d.delete();
                this.i = new BufferedWriter(new OutputStreamWriter(new FileOutputStream(this.b, true), ba2.a));
            } catch (Throwable th) {
                c(bufferedWriter2);
                throw th;
            }
        } catch (Throwable th2) {
            throw th2;
        }
    }

    public final void K() {
        while (this.h > this.f) {
            remove((String) ((Map.Entry) this.j.entrySet().iterator().next()).getKey());
        }
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public synchronized void close() {
        try {
            if (this.i == null) {
                return;
            }
            ArrayList arrayList = new ArrayList(this.j.values());
            int size = arrayList.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayList.get(i);
                i++;
                Editor editor = ((a) obj).f;
                if (editor != null) {
                    editor.abort();
                }
            }
            K();
            c(this.i);
            this.i = null;
        } catch (Throwable th) {
            throw th;
        }
    }

    public void delete() throws IOException {
        close();
        ba2.a(this.a);
    }

    public synchronized void flush() {
        if (this.i == null) {
            throw new IllegalStateException("cache is closed");
        }
        K();
        m(this.i);
    }

    public synchronized Value get(String str) {
        Throwable th;
        try {
            try {
                if (this.i == null) {
                    try {
                        throw new IllegalStateException("cache is closed");
                    } catch (Throwable th2) {
                        th = th2;
                        th = th;
                        throw th;
                    }
                }
                try {
                    a aVar = (a) this.j.get(str);
                    if (aVar == null) {
                        return null;
                    }
                    if (!aVar.e) {
                        return null;
                    }
                    for (File file : aVar.c) {
                        try {
                            if (!file.exists()) {
                                return null;
                            }
                        } catch (Throwable th3) {
                            th = th3;
                            this = this;
                        }
                    }
                    this.k++;
                    this.i.append((CharSequence) "READ");
                    this.i.append(' ');
                    this.i.append((CharSequence) str);
                    this.i.append('\n');
                    if (w()) {
                        this.m.submit(this.n);
                    }
                    return new Value(str, aVar.g, aVar.c, aVar.b);
                } catch (Throwable th4) {
                    th = th4;
                    this = this;
                    th = th;
                }
                throw th;
            } catch (Throwable th5) {
                th = th5;
            }
        } catch (Throwable th6) {
            th = th6;
        }
    }

    public File getDirectory() {
        return this.a;
    }

    public synchronized long getMaxSize() {
        return this.f;
    }

    public final synchronized void i(Editor editor, boolean z) {
        a aVar = editor.a;
        if (aVar.f != editor) {
            throw new IllegalStateException();
        }
        if (z && !aVar.e) {
            for (int i = 0; i < this.g; i++) {
                if (!editor.b[i]) {
                    editor.abort();
                    throw new IllegalStateException("Newly created entry didn't create value for index " + i);
                }
                if (!aVar.d[i].exists()) {
                    editor.abort();
                    return;
                }
            }
        }
        for (int i2 = 0; i2 < this.g; i2++) {
            File file = aVar.d[i2];
            if (!z) {
                l(file);
            } else if (file.exists()) {
                File file2 = aVar.c[i2];
                file.renameTo(file2);
                long j = aVar.b[i2];
                long length = file2.length();
                aVar.b[i2] = length;
                this.h = (this.h - j) + length;
            }
        }
        this.k++;
        aVar.f = null;
        if (aVar.e || z) {
            aVar.e = true;
            this.i.append((CharSequence) "CLEAN");
            this.i.append(' ');
            this.i.append((CharSequence) aVar.a);
            this.i.append((CharSequence) aVar.a());
            this.i.append('\n');
            if (z) {
                long j2 = this.l;
                this.l = 1 + j2;
                aVar.g = j2;
            }
        } else {
            this.j.remove(aVar.a);
            this.i.append((CharSequence) "REMOVE");
            this.i.append(' ');
            this.i.append((CharSequence) aVar.a);
            this.i.append('\n');
        }
        m(this.i);
        if (this.h > this.f || w()) {
            this.m.submit(this.n);
        }
    }

    public synchronized boolean isClosed() {
        return this.i == null;
    }

    public synchronized boolean remove(String str) {
        try {
            if (this.i == null) {
                throw new IllegalStateException("cache is closed");
            }
            a aVar = (a) this.j.get(str);
            if (aVar != null && aVar.f == null) {
                for (int i = 0; i < this.g; i++) {
                    File file = aVar.c[i];
                    if (file.exists() && !file.delete()) {
                        throw new IOException("failed to delete " + file);
                    }
                    long j = this.h;
                    long[] jArr = aVar.b;
                    this.h = j - jArr[i];
                    jArr[i] = 0;
                }
                this.k++;
                this.i.append((CharSequence) "REMOVE");
                this.i.append(' ');
                this.i.append((CharSequence) str);
                this.i.append('\n');
                this.j.remove(str);
                if (w()) {
                    this.m.submit(this.n);
                }
                return true;
            }
            return false;
        } catch (Throwable th) {
            throw th;
        }
    }

    public synchronized void setMaxSize(long j) {
        this.f = j;
        this.m.submit(this.n);
    }

    public synchronized long size() {
        return this.h;
    }

    public final boolean w() {
        int i = this.k;
        return i >= 2000 && i >= this.j.size();
    }

    public Editor edit(String str) {
        return edit(str, -1L);
    }
}
