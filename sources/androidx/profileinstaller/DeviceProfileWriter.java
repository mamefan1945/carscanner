package androidx.profileinstaller;

import android.content.res.AssetManager;
import android.os.Build;
import defpackage.e03;
import defpackage.my1;
import defpackage.px2;
import defpackage.py;
import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.Serializable;
import java.nio.channels.FileChannel;
import java.nio.channels.FileLock;
import java.util.Arrays;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DeviceProfileWriter {
    public final AssetManager a;
    public final Executor b;
    public final ProfileInstaller.DiagnosticsCallback c;
    public final byte[] d;
    public final File e;
    public final String f;
    public final String g;
    public final String h;
    public boolean i = false;
    public py[] j;
    public byte[] k;

    public DeviceProfileWriter(AssetManager assetManager, Executor executor, ProfileInstaller.DiagnosticsCallback diagnosticsCallback, String str, String str2, String str3, File file) {
        this.a = assetManager;
        this.b = executor;
        this.c = diagnosticsCallback;
        this.f = str;
        this.g = str2;
        this.h = str3;
        this.e = file;
        int i = Build.VERSION.SDK_INT;
        byte[] bArr = null;
        if (i >= 24) {
            if (i < 31) {
                switch (i) {
                    case 24:
                    case 25:
                        bArr = ProfileVersion.e;
                        break;
                    case 26:
                        bArr = ProfileVersion.d;
                        break;
                    case 27:
                        bArr = ProfileVersion.c;
                        break;
                    case 28:
                    case 29:
                    case 30:
                        bArr = ProfileVersion.b;
                        break;
                }
            } else {
                bArr = ProfileVersion.a;
            }
        }
        this.d = bArr;
    }

    public final FileInputStream a(AssetManager assetManager, String str) {
        try {
            return assetManager.openFd(str).createInputStream();
        } catch (FileNotFoundException e) {
            String message = e.getMessage();
            if (message == null || !message.contains("compressed")) {
                return null;
            }
            this.c.a();
            return null;
        }
    }

    public final void b(final int i, final Serializable serializable) {
        this.b.execute(new Runnable() { // from class: oy
            @Override // java.lang.Runnable
            public final void run() {
                this.a.c.b(i, serializable);
            }
        });
    }

    public boolean deviceAllowsProfileInstallerAotWrites() {
        if (this.d == null) {
            b(3, Integer.valueOf(Build.VERSION.SDK_INT));
            return false;
        }
        File file = this.e;
        if (!file.exists()) {
            try {
                if (!file.createNewFile()) {
                    b(4, null);
                    return false;
                }
            } catch (IOException unused) {
                b(4, null);
                return false;
            }
        } else if (!file.canWrite()) {
            b(4, null);
            return false;
        }
        this.i = true;
        return true;
    }

    public DeviceProfileWriter read() {
        FileInputStream fileInputStreamA;
        py[] pyVarArrT;
        int i;
        AssetManager assetManager = this.a;
        ProfileInstaller.DiagnosticsCallback diagnosticsCallback = this.c;
        DeviceProfileWriter deviceProfileWriter = null;
        if (!this.i) {
            my1.k("This device doesn't support aot. Did you call deviceSupportsAotProfile()?");
            return null;
        }
        byte[] bArr = this.d;
        if (bArr != null) {
            try {
                fileInputStreamA = a(assetManager, this.g);
            } catch (FileNotFoundException e) {
                diagnosticsCallback.b(6, e);
                fileInputStreamA = null;
            } catch (IOException e2) {
                diagnosticsCallback.b(7, e2);
                fileInputStreamA = null;
            }
            try {
                if (fileInputStreamA != null) {
                    try {
                        try {
                            if (!Arrays.equals(e03.a, px2.o(fileInputStreamA, 4))) {
                                throw new IllegalStateException("Invalid magic");
                            }
                            pyVarArrT = e03.t(fileInputStreamA, px2.o(fileInputStreamA, 4), this.f);
                            try {
                                fileInputStreamA.close();
                            } catch (IOException e3) {
                                diagnosticsCallback.b(7, e3);
                            }
                            this.j = pyVarArrT;
                        } catch (IllegalStateException e4) {
                            diagnosticsCallback.b(8, e4);
                            try {
                                fileInputStreamA.close();
                            } catch (IOException e5) {
                                diagnosticsCallback.b(7, e5);
                            }
                            pyVarArrT = null;
                        }
                    } catch (IOException e6) {
                        diagnosticsCallback.b(7, e6);
                        fileInputStreamA.close();
                        pyVarArrT = null;
                    }
                }
                py[] pyVarArr = this.j;
                if (pyVarArr != null && (i = Build.VERSION.SDK_INT) >= 24 && (i >= 31 || i == 24 || i == 25)) {
                    try {
                        FileInputStream fileInputStreamA2 = a(assetManager, this.h);
                        if (fileInputStreamA2 != null) {
                            try {
                                if (!Arrays.equals(e03.b, px2.o(fileInputStreamA2, 4))) {
                                    throw new IllegalStateException("Invalid magic");
                                }
                                this.j = e03.q(fileInputStreamA2, px2.o(fileInputStreamA2, 4), bArr, pyVarArr);
                                fileInputStreamA2.close();
                                deviceProfileWriter = this;
                            } catch (Throwable th) {
                                try {
                                    fileInputStreamA2.close();
                                } catch (Throwable th2) {
                                    th.addSuppressed(th2);
                                }
                                throw th;
                            }
                        } else if (fileInputStreamA2 != null) {
                            fileInputStreamA2.close();
                        }
                    } catch (FileNotFoundException e7) {
                        diagnosticsCallback.b(9, e7);
                    } catch (IOException e8) {
                        diagnosticsCallback.b(7, e8);
                    } catch (IllegalStateException e9) {
                        this.j = null;
                        diagnosticsCallback.b(8, e9);
                    }
                    if (deviceProfileWriter != null) {
                        return deviceProfileWriter;
                    }
                }
            } catch (Throwable th3) {
                try {
                    fileInputStreamA.close();
                } catch (IOException e10) {
                    diagnosticsCallback.b(7, e10);
                }
                throw th3;
            }
        }
        return this;
    }

    public DeviceProfileWriter transcodeIfNeeded() {
        byte[] bArr;
        ProfileInstaller.DiagnosticsCallback diagnosticsCallback = this.c;
        py[] pyVarArr = this.j;
        if (pyVarArr == null || (bArr = this.d) == null) {
            return this;
        }
        if (!this.i) {
            my1.k("This device doesn't support aot. Did you call deviceSupportsAotProfile()?");
            return null;
        }
        try {
            ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream();
            try {
                byteArrayOutputStream.write(e03.a);
                byteArrayOutputStream.write(bArr);
                if (e03.A(byteArrayOutputStream, bArr, pyVarArr)) {
                    this.k = byteArrayOutputStream.toByteArray();
                    byteArrayOutputStream.close();
                    this.j = null;
                    return this;
                }
                diagnosticsCallback.b(5, null);
                this.j = null;
                byteArrayOutputStream.close();
                return this;
            } catch (Throwable th) {
                try {
                    byteArrayOutputStream.close();
                } catch (Throwable th2) {
                    th.addSuppressed(th2);
                }
                throw th;
            }
        } catch (IOException e) {
            diagnosticsCallback.b(7, e);
        } catch (IllegalStateException e2) {
            diagnosticsCallback.b(8, e2);
        }
    }

    public boolean write() {
        byte[] bArr = this.k;
        if (bArr != null) {
            if (!this.i) {
                my1.k("This device doesn't support aot. Did you call deviceSupportsAotProfile()?");
                return false;
            }
            try {
                try {
                    ByteArrayInputStream byteArrayInputStream = new ByteArrayInputStream(bArr);
                    try {
                        FileOutputStream fileOutputStream = new FileOutputStream(this.e);
                        try {
                            FileChannel channel = fileOutputStream.getChannel();
                            try {
                                FileLock fileLockTryLock = channel.tryLock();
                                if (fileLockTryLock != null) {
                                    try {
                                        if (fileLockTryLock.isValid()) {
                                            byte[] bArr2 = new byte[512];
                                            while (true) {
                                                int i = byteArrayInputStream.read(bArr2);
                                                if (i <= 0) {
                                                    b(1, null);
                                                    fileLockTryLock.close();
                                                    channel.close();
                                                    fileOutputStream.close();
                                                    byteArrayInputStream.close();
                                                    this.k = null;
                                                    this.j = null;
                                                    return true;
                                                }
                                                fileOutputStream.write(bArr2, 0, i);
                                            }
                                        }
                                    } catch (Throwable th) {
                                        if (fileLockTryLock != null) {
                                            try {
                                                fileLockTryLock.close();
                                            } catch (Throwable th2) {
                                                th.addSuppressed(th2);
                                            }
                                        }
                                        throw th;
                                    }
                                }
                                throw new IOException("Unable to acquire a lock on the underlying file channel.");
                            } catch (Throwable th3) {
                                if (channel != null) {
                                    try {
                                        channel.close();
                                    } catch (Throwable th4) {
                                        th3.addSuppressed(th4);
                                    }
                                }
                                throw th3;
                            }
                        } catch (Throwable th5) {
                            try {
                                fileOutputStream.close();
                            } catch (Throwable th6) {
                                th5.addSuppressed(th6);
                            }
                            throw th5;
                        }
                    } catch (Throwable th7) {
                        try {
                            byteArrayInputStream.close();
                        } catch (Throwable th8) {
                            th7.addSuppressed(th8);
                        }
                        throw th7;
                    }
                } catch (FileNotFoundException e) {
                    b(6, e);
                    this.k = null;
                    this.j = null;
                    return false;
                } catch (IOException e2) {
                    b(7, e2);
                    this.k = null;
                    this.j = null;
                    return false;
                }
            } catch (Throwable th9) {
                this.k = null;
                this.j = null;
                throw th9;
            }
        }
        return false;
    }
}
