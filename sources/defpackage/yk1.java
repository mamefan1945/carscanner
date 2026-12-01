package defpackage;

import android.content.Context;
import android.content.SharedPreferences;
import androidx.room.migration.Migration;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.work.impl.utils.IdGeneratorKt;
import androidx.work.impl.utils.PreferenceUtils;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yk1 extends Migration {
    public final /* synthetic */ byte a = 1;
    public final Context b;

    public yk1(Context context) {
        super(9, 10);
        this.b = context;
    }

    @Override // androidx.room.migration.Migration
    public final void migrate(SupportSQLiteDatabase supportSQLiteDatabase) {
        byte b = this.a;
        Context context = this.b;
        supportSQLiteDatabase.getClass();
        switch (b) {
            case 0:
                if (this.endVersion >= 10) {
                    supportSQLiteDatabase.t(new Object[]{PreferenceUtils.KEY_RESCHEDULE_NEEDED, 1});
                    return;
                } else {
                    context.getSharedPreferences(PreferenceUtils.PREFERENCES_FILE_NAME, 0).edit().putBoolean(PreferenceUtils.KEY_RESCHEDULE_NEEDED, true).apply();
                    return;
                }
            default:
                supportSQLiteDatabase.h(PreferenceUtils.CREATE_PREFERENCE);
                PreferenceUtils.migrateLegacyPreferences(context, supportSQLiteDatabase);
                context.getClass();
                SharedPreferences sharedPreferences = context.getSharedPreferences(IdGeneratorKt.PREFERENCE_FILE_KEY, 0);
                if (sharedPreferences.contains(IdGeneratorKt.NEXT_JOB_SCHEDULER_ID_KEY) || sharedPreferences.contains(IdGeneratorKt.NEXT_JOB_SCHEDULER_ID_KEY)) {
                    int i = sharedPreferences.getInt(IdGeneratorKt.NEXT_JOB_SCHEDULER_ID_KEY, 0);
                    int i2 = sharedPreferences.getInt(IdGeneratorKt.NEXT_ALARM_MANAGER_ID_KEY, 0);
                    supportSQLiteDatabase.d();
                    try {
                        supportSQLiteDatabase.t(new Object[]{IdGeneratorKt.NEXT_JOB_SCHEDULER_ID_KEY, Integer.valueOf(i)});
                        supportSQLiteDatabase.t(new Object[]{IdGeneratorKt.NEXT_ALARM_MANAGER_ID_KEY, Integer.valueOf(i2)});
                        sharedPreferences.edit().clear().apply();
                        supportSQLiteDatabase.u();
                        return;
                    } finally {
                        supportSQLiteDatabase.A();
                    }
                }
                return;
        }
    }

    public yk1(Context context, int i, int i2) {
        super(i, i2);
        this.b = context;
    }
}
