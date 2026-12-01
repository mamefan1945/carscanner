package defpackage;

import android.content.Context;
import androidx.work.Logger;
import java.io.File;
import java.util.Collections;
import java.util.LinkedHashMap;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pg2 {
    public static final pg2 INSTANCE = new pg2();

    public static final void a(Context context) {
        Map mapSingletonMap;
        context.getClass();
        INSTANCE.getClass();
        File databasePath = context.getDatabasePath(qg2.WORK_DATABASE_NAME);
        databasePath.getClass();
        if (databasePath.exists()) {
            Logger.get().debug(qg2.a, "Migrating WorkDatabase to the no-backup directory");
            File databasePath2 = context.getDatabasePath(qg2.WORK_DATABASE_NAME);
            databasePath2.getClass();
            File noBackupFilesDir = context.getNoBackupFilesDir();
            noBackupFilesDir.getClass();
            String[] strArr = qg2.b;
            int iB = wv0.B(strArr.length);
            if (iB < 16) {
                iB = 16;
            }
            LinkedHashMap linkedHashMap = new LinkedHashMap(iB);
            for (String str : strArr) {
                linkedHashMap.put(new File(databasePath2.getPath() + str), new File(noBackupFilesDir.getPath() + str));
            }
            if (linkedHashMap.isEmpty()) {
                mapSingletonMap = Collections.singletonMap(databasePath2, noBackupFilesDir);
                mapSingletonMap.getClass();
            } else {
                LinkedHashMap linkedHashMap2 = new LinkedHashMap(linkedHashMap);
                linkedHashMap2.put(databasePath2, noBackupFilesDir);
                mapSingletonMap = linkedHashMap2;
            }
            for (Map.Entry entry : mapSingletonMap.entrySet()) {
                File file = (File) entry.getKey();
                File file2 = (File) entry.getValue();
                if (file.exists()) {
                    if (file2.exists()) {
                        Logger.get().warning(qg2.a, "Over-writing contents of " + file2);
                    }
                    Logger.get().debug(qg2.a, file.renameTo(file2) ? "Migrated " + file + "to " + file2 : "Renaming " + file + " to " + file2 + " failed");
                }
            }
        }
    }
}
