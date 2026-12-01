package defpackage;

import android.content.Context;
import android.util.Log;
import androidx.room.DatabaseConfiguration;
import androidx.room.Room;
import androidx.room.RoomDatabase;
import androidx.room.util.DBUtil;
import androidx.room.util.FileUtil;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.sqlite.db.SupportSQLiteOpenHelper;
import androidx.sqlite.db.framework.FrameworkSQLiteOpenHelperFactory;
import androidx.sqlite.util.ProcessLock;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.nio.channels.Channels;
import java.nio.channels.FileChannel;
import java.nio.channels.ReadableByteChannel;
import java.util.concurrent.Callable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class kc1 implements SupportSQLiteOpenHelper, xx {
    public final Context a;
    public final String b;
    public final File c;
    public final Callable d;
    public final int e;
    public final SupportSQLiteOpenHelper f;
    public DatabaseConfiguration g;
    public boolean h;

    public kc1(Context context, String str, File file, Callable callable, int i, SupportSQLiteOpenHelper supportSQLiteOpenHelper) {
        context.getClass();
        supportSQLiteOpenHelper.getClass();
        this.a = context;
        this.b = str;
        this.c = file;
        this.d = callable;
        this.e = i;
        this.f = supportSQLiteOpenHelper;
    }

    @Override // defpackage.xx
    public final SupportSQLiteOpenHelper a() {
        return this.f;
    }

    public final void c(File file, boolean z) throws Throwable {
        ReadableByteChannel readableByteChannelNewChannel;
        Context context = this.a;
        String str = this.b;
        if (str != null) {
            readableByteChannelNewChannel = Channels.newChannel(context.getAssets().open(str));
            readableByteChannelNewChannel.getClass();
        } else {
            File file2 = this.c;
            if (file2 != null) {
                readableByteChannelNewChannel = new FileInputStream(file2).getChannel();
                readableByteChannelNewChannel.getClass();
            } else {
                Callable callable = this.d;
                if (callable == null) {
                    my1.k("copyFromAssetPath, copyFromFile and copyFromInputStream are all null!");
                    return;
                }
                try {
                    readableByteChannelNewChannel = Channels.newChannel((InputStream) callable.call());
                    readableByteChannelNewChannel.getClass();
                } catch (Exception e) {
                    throw new IOException("inputStreamCallable exception on call", e);
                }
            }
        }
        File fileCreateTempFile = File.createTempFile("room-copy-helper", ".tmp", context.getCacheDir());
        fileCreateTempFile.deleteOnExit();
        FileChannel channel = new FileOutputStream(fileCreateTempFile).getChannel();
        channel.getClass();
        FileUtil.copy(readableByteChannelNewChannel, channel);
        File parentFile = file.getParentFile();
        if (parentFile != null && !parentFile.exists() && !parentFile.mkdirs()) {
            v20.g(file.getAbsolutePath(), "Failed to create directories for ");
            return;
        }
        DatabaseConfiguration databaseConfiguration = this.g;
        if (databaseConfiguration == null) {
            im0.v("databaseConfiguration");
            throw null;
        }
        if (databaseConfiguration.prepackagedDatabaseCallback != null) {
            try {
                int version = DBUtil.readVersion(fileCreateTempFile);
                SupportSQLiteOpenHelper supportSQLiteOpenHelperCreate = new FrameworkSQLiteOpenHelperFactory().create(SupportSQLiteOpenHelper.Configuration.Companion.builder(context).name(fileCreateTempFile.getAbsolutePath()).callback(new jc1(version, version >= 1 ? version : 1)).build());
                try {
                    SupportSQLiteDatabase supportSQLiteDatabaseY = z ? supportSQLiteOpenHelperCreate.y() : supportSQLiteOpenHelperCreate.x();
                    DatabaseConfiguration databaseConfiguration2 = this.g;
                    if (databaseConfiguration2 == null) {
                        im0.v("databaseConfiguration");
                        throw null;
                    }
                    RoomDatabase.PrepackagedDatabaseCallback prepackagedDatabaseCallback = databaseConfiguration2.prepackagedDatabaseCallback;
                    prepackagedDatabaseCallback.getClass();
                    prepackagedDatabaseCallback.onOpenPrepackagedDatabase(supportSQLiteDatabaseY);
                    y23.j(supportSQLiteOpenHelperCreate, null);
                } catch (Throwable th) {
                    try {
                        throw th;
                    } catch (Throwable th2) {
                        y23.j(supportSQLiteOpenHelperCreate, th);
                        throw th2;
                    }
                }
            } catch (IOException e2) {
                oc1.g("Malformed database file, unable to read version.", e2);
                return;
            }
        }
        if (fileCreateTempFile.renameTo(file)) {
            return;
        }
        throw new IOException("Failed to move intermediate file (" + fileCreateTempFile.getAbsolutePath() + ") to destination (" + file.getAbsolutePath() + ").");
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final synchronized void close() {
        this.f.close();
        this.h = false;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final String getDatabaseName() {
        return this.f.getDatabaseName();
    }

    public final void i(boolean z) {
        String databaseName = this.f.getDatabaseName();
        if (databaseName == null) {
            my1.k("Required value was null.");
            return;
        }
        Context context = this.a;
        File databasePath = context.getDatabasePath(databaseName);
        DatabaseConfiguration databaseConfiguration = this.g;
        if (databaseConfiguration == null) {
            im0.v("databaseConfiguration");
            throw null;
        }
        ProcessLock processLock = new ProcessLock(databaseName, context.getFilesDir(), databaseConfiguration.multiInstanceInvalidation);
        try {
            processLock.lock(processLock.a);
            if (!databasePath.exists()) {
                try {
                    c(databasePath, z);
                    processLock.unlock();
                    return;
                } catch (IOException e) {
                    throw new RuntimeException("Unable to copy database file.", e);
                }
            }
            try {
                int version = DBUtil.readVersion(databasePath);
                int i = this.e;
                if (version == i) {
                    processLock.unlock();
                    return;
                }
                DatabaseConfiguration databaseConfiguration2 = this.g;
                if (databaseConfiguration2 == null) {
                    im0.v("databaseConfiguration");
                    throw null;
                }
                if (databaseConfiguration2.migrationContainer.findMigrationPath(version, i) != null) {
                    processLock.unlock();
                    return;
                }
                DatabaseConfiguration databaseConfiguration3 = this.g;
                if (databaseConfiguration3 == null) {
                    im0.v("databaseConfiguration");
                    throw null;
                }
                if (databaseConfiguration3.isMigrationRequired(version, i)) {
                    processLock.unlock();
                    return;
                }
                if (context.deleteDatabase(databaseName)) {
                    try {
                        c(databasePath, z);
                    } catch (IOException e2) {
                        Log.w(Room.LOG_TAG, "Unable to copy database file.", e2);
                    }
                } else {
                    Log.w(Room.LOG_TAG, "Failed to delete database file (" + databaseName + ") for a copy destructive migration.");
                }
                processLock.unlock();
                return;
            } catch (IOException e3) {
                Log.w(Room.LOG_TAG, "Unable to read database version.", e3);
                processLock.unlock();
                return;
            }
        } catch (Throwable th) {
            processLock.unlock();
            throw th;
        }
        processLock.unlock();
        throw th;
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final void setWriteAheadLoggingEnabled(boolean z) {
        this.f.setWriteAheadLoggingEnabled(z);
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final SupportSQLiteDatabase x() {
        if (!this.h) {
            i(false);
            this.h = true;
        }
        return this.f.x();
    }

    @Override // androidx.sqlite.db.SupportSQLiteOpenHelper
    public final SupportSQLiteDatabase y() {
        if (!this.h) {
            i(true);
            this.h = true;
        }
        return this.f.y();
    }
}
